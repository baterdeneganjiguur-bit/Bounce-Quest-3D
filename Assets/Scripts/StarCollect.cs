
using UnityEngine;
using TMPro;

public class StarCollect : MonoBehaviour
{
    public TMP_Text starText;

    private int starCount = 0;
    private bool hasWon = false;

    private BallAgent agent;

    private void Start()
    {
        agent = GetComponent<BallAgent>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Star"))
        {
            starCount++;

            if (agent != null)
                agent.AddReward(1f);

            if (starText != null)
                starText.text = "Stars: " + starCount;

            other.gameObject.SetActive(false);

            if (agent != null)
                agent.UpdateStarDistance();
        }

        if (other.CompareTag("Finish"))
        {
            if (starCount >= 5 && !hasWon)
            {
                hasWon = true;

                Debug.Log("YOU WIN! ALL 5 STARS COLLECTED!");

                if (starText != null)
                    starText.text = "YOU WIN!";

                if (agent != null)
                {
                    agent.FinishEpisode(
                        5f,
                        "EPISODE COMPLETED: PLAYER WON"
                    );
                }
            }
            else if (starCount < 5)
            {
                Debug.Log("Collect all 5 stars first!");

                if (agent != null)
                    agent.AddReward(-0.1f);
            }
        }
    }

    public void ResetProgress()
    {
        starCount = 0;
        hasWon = false;

        if (starText != null)
            starText.text = "Stars: 0";
    }
}
