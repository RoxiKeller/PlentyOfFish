using UnityEngine;

public class MatchmakingUI : MonoBehaviour
{
    [Header("Generation")]
    [SerializeField] private FishGenerator fishGenerator;
    [SerializeField] private int fishCount = 10;

    [Header("Fish List")]
    [SerializeField] private Transform fishCardContainer;
    [SerializeField] private FishCardUI fishCardPrefab;

    [Header("Profiles")]
    [SerializeField] private FishProfileUI playerFishProfile;
    [SerializeField] private FishProfileUI selectedFishProfile;

    private FishData playerFish;
    private FishData selectedFish;

    private void Start()
    {
        playerFish = fishGenerator.GenerateFish();

        playerFishProfile.Display(playerFish);
        selectedFishProfile.gameObject.SetActive(false);

        GenerateFishList();
    }

    private void GenerateFishList()
    {
        for (int i = 0; i < fishCount; i++)
        {
            FishData fish = fishGenerator.GenerateFish();

            FishCardUI card = Instantiate(
                fishCardPrefab,
                fishCardContainer
            );

            card.Initialize(fish, SelectFish);
        }
    }

    private void SelectFish(FishData fish)
    {
        selectedFish = fish;

        selectedFishProfile.gameObject.SetActive(true);

        playerFishProfile.Display(playerFish, selectedFish);
        selectedFishProfile.Display(selectedFish, playerFish);
    }
}