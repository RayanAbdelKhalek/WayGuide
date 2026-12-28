using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayGuide.Buildings;
using WayGuide.Navigation;
using WayGuide.Core;
using static WayGuide.Core.AppSettings;

namespace WayGuide.UI
{
    /// <summary>Maps navigation state to the saved sheet. Inspection is local until explicitly accepted.</summary>
    public sealed class NavigationSheet : MonoBehaviour
    {
        public BottomSheet sheet;
        public BuildingNavigation navigation;
        public BuildingView view;
        public GameObject browse, endpoints, inspection, placement;
        public Button preference, navigate, confirm, switchEndpoint;
        public TMP_Text alternative;
        public TMP_Text status, detail, startLabel, endLabel, preferenceLabel, roomInfo, confirmLabel;
        public Image connector, symbol;
        public Sprite stairs, lift, pin, directions, warning;
        private RoomLocation room;
        private NavigationSession Session => navigation.Session;
        [Min(120)] public float roomHeight = 250, placementHeight = 222;
        [Min(200)] public float endpointsHeight = 272;
        private int revision = -1;
        private CalculationStatus lastStatus;
        private bool overview;

        public static SheetState DefaultState(NavigationSession session, bool inspecting)
        {
            if (inspecting) return SheetState.Expanded;
            if (session.Mode != SelectionMode.None || session.Route != null ||
                session.Status == CalculationStatus.Calculating) return SheetState.Collapsed;
            return session.Origin == null && session.Destination == null ? SheetState.Hidden : SheetState.Expanded;
        }

        public void Inspect(RoomLocation selected)
        {
            room = selected;
            Present(true);
        }
        public void SwitchEndpoint()
        {
            if (Session.Mode == SelectionMode.Origin) navigation.SetDestination();
            else navigation.SetOrigin();
        }

        public void Dismiss() => Inspect(null);
        public void UseRoom()
        {
            if (!room) return;
            var selected = room;
            room = null;
            navigation.SetDestination();
            if (navigation.SelectRoom(selected)) navigation.Confirm();
        }
        public bool HandleBack()
        {
            if (room) { Dismiss(); return true; }
            if (sheet.State != SheetState.Expanded) return false;
            sheet.Show(SheetState.Collapsed);
            return true;
        }

        private static string Endpoint(NavigationEndpoint point,string empty)
        {
            if (point == null) return Text(empty);
            return point.Room ? Text("room",point.Room.Metadata.code,RoomName(point.Room.Metadata)) :
                Floor(point.Floor.Floor.DisplayName);
        }

        public void Present(bool force = false)
        {
            bool changed = revision != Session.Revision || lastStatus != Session.Status || overview != view.IsOverview;
            if (changed) room = null;
            revision = Session.Revision;
            lastStatus = Session.Status;
            overview = view.IsOverview;
            var state = DefaultState(Session,room);
            sheet.Placing = Session.Mode != SelectionMode.None;
            float body = room ? roomHeight : sheet.Placing ? placementHeight : endpointsHeight;
            if (!Mathf.Approximately(sheet.content.rect.height,body))
                sheet.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,body);
            browse.SetActive(state == SheetState.Hidden);
            if (force || changed || state == SheetState.Hidden) sheet.Show(state);
            if (state == SheetState.Hidden) return;

            bool editing = Session.Mode != SelectionMode.None;
            bool starting = Session.Mode == SelectionMode.Origin;
            bool ready = Session.Route != null;
            bool failed = Session.Error != null;
            bool pending = Session.Pending != null;
            inspection.SetActive(room);
            placement.SetActive(editing);
            endpoints.SetActive(!room && !editing);
            symbol.sprite = failed ? warning : room ? pin : directions;
            status.color = failed ? Current.theme.error : Current.theme.ink;
            detail.text = "";
            if (room)
            {
                var data = room.Metadata;
                status.text = RoomName(data);
                detail.text = Text("title",data.code,Floor(data.floorName));
                roomInfo.text = Category(data.category);
                if (data.professors != null)
                    foreach (var professor in data.professors)
                        roomInfo.text += "  ·  " + professor.title + " " + professor.displayName;
                return;
            }
            if (editing)
            {
                status.text = Text(starting ? "start" : "end");
                detail.text = pending ? (Session.Pending.Room ? Endpoint(Session.Pending,"drag") : Text("drag")) :
                    Text(overview ? "pickFloor" : starting ? "tapStart" : "tapEnd");
                // Before a pick, either endpoint may be set first. Never overwrite an
                // existing pending selection just to change the search purpose.
                switchEndpoint.gameObject.SetActive(!pending);
                alternative.text = Text(starting ? "chooseDestination" : "chooseStart");
                confirm.gameObject.SetActive(pending);
                confirmLabel.text = Text("confirm");
                return;
            }
            startLabel.text = Endpoint(Session.Origin,"start");
            endLabel.text = Endpoint(Session.Destination,"end");
            bool calculating = Session.Status == CalculationStatus.Calculating;
            bool both = Session.Origin != null && Session.Destination != null;
            bool connectorChoice = both && navigation.Planner.HasElevator && Session.Origin.Floor != Session.Destination.Floor;
            preference.gameObject.SetActive(connectorChoice && !calculating);
            navigate.gameObject.SetActive(Session.CanNavigate && !ready);
            preferenceLabel.text = Text(Session.Preference == ConnectorKind.Stairs ? "stairs" : "lift");
            connector.sprite = Session.Preference == ConnectorKind.Stairs ? stairs : lift;
            status.text = Text(failed ? "shortError" : calculating ? "calculating" :
                ready ? Session.Route.StairFallback ? "shortFallback" : "shortReady" : "directions");
            detail.text = Text("journey",Short(Session.Origin,"start"),Short(Session.Destination,"end"));
        }
        private static string Short(NavigationEndpoint value,string fallback) =>
            value?.Room ? value.Room.Metadata.code : Endpoint(value,fallback);
    }
}
