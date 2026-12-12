using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PlayerClass = IdleDefenseSurvival.Player.Player;
using IdleDefenseSurvival.Core;
using IdleDefenseSurvival.UI;

namespace IdleDefenseSurvival.Laboratory
{
    public class LaboratoryManager : MonoBehaviour
    {
        private static LaboratoryManager _instance;
        public static LaboratoryManager Instance => _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            _instance = null;
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        #region UI Navigation
        public void OpenLaboratory() => SceneLoader.Instance.LoadLaboratory();
        #endregion
    }


}
