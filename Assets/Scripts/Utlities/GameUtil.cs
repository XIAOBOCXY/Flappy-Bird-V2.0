using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class GameUTIL : Singleton<GameUTIL>
{
    public bool InScreen(Vector3 pos)
    {
        return Screen.safeArea.Contains(Camera.main.WorldToScreenPoint(pos));
    }
}
