using Core.EventSystems;
using GH.Handlers;

namespace Core
{
    public static class UIEvents
    {
        public static ChangeUIStateEvent ChangeUIState = new ChangeUIStateEvent();
        public static UpgradeButtonClickedEvent UpgradeButtonClicked = new UpgradeButtonClickedEvent();
        public static GameStartedEvent GameStartedEvent = new GameStartedEvent();
    }
    public class ChangeUIStateEvent : GameEvent
    {
        public UIStateType targetState;

        public ChangeUIStateEvent Initialize(UIStateType targetState)
        {
            this.targetState = targetState;
            return this;
        }
    }
    public class UpgradeButtonClickedEvent : GameEvent
    {
        public int upgradeCount; 
        public UpgradeButtonClickedEvent Initialize(int upgradeCount)
        {
            this.upgradeCount = upgradeCount;
            return this;
        }
    }
    public class GameStartedEvent : GameEvent
    {
    }
}