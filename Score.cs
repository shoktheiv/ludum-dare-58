using UnityEngine;
using System.Collections;
using TMPro;

public class Score : MonoBehaviour
{
    public float jumpRange;
    public TextMeshProUGUI scoreText;

    public void SetJump(Vector3 pos, int score)
    {
        transform.position = pos;
        StartCoroutine(Jump(score));
    }
    
    IEnumerator Jump(int score)
    {
        scoreText.text = score.ToString();
        Vector3 desiredPos = transform.position + Vector3.up * jumpRange;
        GetComponent<CanvasGroup>().alpha = 0;
        scoreText.fontSize = 0f;
        while (Vector3.Distance(transform.position, desiredPos) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, desiredPos, 2 * Time.deltaTime);
            GetComponent<CanvasGroup>().alpha = Mathf.Lerp(GetComponent<CanvasGroup>().alpha, 1, 2 * Time.deltaTime);
            scoreText.fontSize = Mathf.Lerp(scoreText.fontSize, 2, 2 * Time.deltaTime);
            transform.LookAt(PlayerMovement.instance.transform.position);
            yield return new WaitForFixedUpdate();
        }
        scoreText.text = "";
    }
}
