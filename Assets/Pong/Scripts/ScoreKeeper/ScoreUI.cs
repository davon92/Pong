using System.Text;
using TMPro;
using UnityEngine;


public class ScoreUI : MonoBehaviour
{
        public TextMeshProUGUI scoreText;
        
        public void UpdateText(int leftScore, int rightScore)
        { 
                scoreText.text = leftScore + " : " + rightScore;
        }
}
