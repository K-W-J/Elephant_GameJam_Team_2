using System.Collections.Generic;
using Core;
using Core.EventSystems;
using UnityEngine;

namespace GH.Handlers
{
    public class UIStateMachine : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiEventChannel;
        [SerializeField] private UIState[] states;
        [SerializeField] private UIStateType initializeState;
        private Dictionary<UIStateType, UIState> _stateDictionary;
        private UIState _currentState;

        private void Awake()
        {
            _stateDictionary = new Dictionary<UIStateType, UIState>();
            foreach (var state in states)
            {
                _stateDictionary.Add(state.StateType, state);
                state.Hide();
            }

            ChangeState(initializeState);

            uiEventChannel.AddListener<ChangeUIStateEvent>(HandleChangeUIState);
        }
        
        private void OnDestroy()
        {
            uiEventChannel.RemoveListener<ChangeUIStateEvent>(HandleChangeUIState);
        }

        private void HandleChangeUIState(ChangeUIStateEvent obj) => ChangeState(obj.targetState);

        public void ChangeState(UIStateType type)
        {
            if (!_stateDictionary.TryGetValue(type, out var state))
            {
                Debug.LogError($"Cannot find UI State for {type}");
                return;
            }

            _currentState?.Hide();
            _currentState = state;
            _currentState.Show();
        }
    }
}