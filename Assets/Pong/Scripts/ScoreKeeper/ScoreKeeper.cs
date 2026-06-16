using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
   public int LeftScore = 0;
   public int RightScore = 0;
   public ScoreUI ScoreUI;

   private void Start()
   {
      UpdateScoreText();
   }

   public void ScoreGoal(GoalSide goalSide)
   {
      if (goalSide == GoalSide.Left)
      {
         RightScore++;
      }
      else
      {
         LeftScore++;
      }

      UpdateScoreText();
   }

   public void ResetScore()
   {
      LeftScore = 0;
      RightScore = 0;
      UpdateScoreText();
   }

   private void UpdateScoreText()
   {
      if (ScoreUI == null)
      {
         return;
      }

      ScoreUI.UpdateText(LeftScore, RightScore);
   }
}
