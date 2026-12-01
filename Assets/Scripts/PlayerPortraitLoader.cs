using UnityEngine;

public class PlayerPortraitLoader : MonoBehaviour
{
    [SerializeField] private WardrobeDatabaseSO wardrobeDatabase;
    [SerializeField] private PaperDollLayerGroup playerDoll;

    private void Start()
    {
        if (wardrobeDatabase != null && playerDoll != null)
        {
            wardrobeDatabase.ApplyProfileToDoll(CharacterCreatorController.CurrentPlayerProfile, playerDoll);
        }
    }
}