using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement; 
using TMPro;
using System.Collections;
using System.Linq;

public class MatchManager : MonoBehaviourPunCallbacks
{
    public static MatchManager instance;

    [Header("Match Settings")]
    public float matchLength = 300f; // 5 minutes
    private float currentTime;
    private bool matchEnded = false;

    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public GameObject endScreen;
    public Transform leaderboardContainer;
    public GameObject leaderboardEntryPrefab;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentTime = matchLength;
        if (endScreen != null) endScreen.SetActive(false);
    }

    void Update()
    {
        // Only the Master Client updates and syncs the timer
        if (PhotonNetwork.IsMasterClient && !matchEnded && photonView != null)
        {
            currentTime -= Time.deltaTime;
            photonView.RPC("UpdateTimer", RpcTarget.All, currentTime);

            if (currentTime <= 0)
            {
                photonView.RPC("EndMatch", RpcTarget.All);
            }
        }
    }

    [PunRPC]
    void UpdateTimer(float timeRemaining)
    {
        currentTime = timeRemaining;
        if (timerText != null) timerText.text = Mathf.CeilToInt(currentTime).ToString();
    }

    [PunRPC]
    void EndMatch()
    {
        if (matchEnded) return;
        matchEnded = true;

        if (endScreen != null) endScreen.SetActive(true);

        // Clear previous leaderboard entries
        if (leaderboardContainer != null)
        {
            foreach (Transform child in leaderboardContainer)
            {
                Destroy(child.gameObject);
            }
        }

        // Sort players by kills 

        var sortedPlayers = PhotonNetwork.PlayerList
            .OrderByDescending(p =>
            {
                if (p.CustomProperties.TryGetValue("kills", out object k))
                    return (int)k;
                return 0;
            })
            .ToList();

        // Build the leaderboard UI
        foreach (Player p in sortedPlayers)
        {
            int kills = 0;
            int deaths = 0;

            if (p.CustomProperties.TryGetValue("kills", out object k))
                kills = (int)k;
            if (p.CustomProperties.TryGetValue("deaths", out object d))
                deaths = (int)d;

            if (leaderboardEntryPrefab != null && leaderboardContainer != null)
            {
                GameObject entry = Instantiate(leaderboardEntryPrefab, leaderboardContainer);
                TextMeshProUGUI entryText = entry.GetComponentInChildren<TextMeshProUGUI>();
                if (entryText != null)
                {
                    entryText.text = $"{p.NickName} | {kills} K / {deaths} D";
                }
            }
        }

        // After a delay, leave the room. This will trigger OnLeftRoom which loads the Menu scene.
        StartCoroutine(ReturnToMenu(20f));
    }

    IEnumerator ReturnToMenu(float delay)
    {
        yield return new WaitForSeconds(delay);
        PhotonNetwork.LeaveRoom(); // This is the crucial line
    }

    // This callback is called AFTER we have successfully left the Photon Room.
    public override void OnLeftRoom()
    {
        // Now load the Menu scene, which contains the RoomMenu GameObject.
        SceneManager.LoadScene("Menu");
    }
}