using UnityEngine;

namespace SeguryOpenWorld
{
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            if (GetComponent<GameEconomy>() == null)
                gameObject.AddComponent<GameEconomy>();
        }

        private void Start()
        {
            Debug.Log("SEGURY OPEN WORLD - SYSTEM ONLINE");
        }
    }
}
