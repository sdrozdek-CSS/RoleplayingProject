using UnityEngine;

public class NonPlayerPortraitLoader : MonoBehaviour
{
    [SerializeField] private OtherWardrobeDatabaseSO wardrobeDatabase;
    [SerializeField] private NonPlayerPaperDollLayerGroup playerDoll;

    private void Start()
    {
        if (wardrobeDatabase != null && playerDoll != null)
        {
            //wardrobeDatabase.ApplyProfileToNPC(playerDoll);
        }
    }
}