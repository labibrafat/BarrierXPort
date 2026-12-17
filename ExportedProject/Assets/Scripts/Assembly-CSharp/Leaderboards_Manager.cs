using UnityEngine;
using UnityEngine.UI;

public class Leaderboards_Manager : MonoBehaviour
{
	public string[] l_ID = new string[7];
	public string[] a_ID = new string[6];
	public string[] ios_l_ID = new string[7];
	public string[] ios_a_ID = new string[6];
	public Sprite GameCenter_icon;
	public Sprite GameServices_icon;
	public Image[] icons;
	public Image sign_icon;

	public void Sign_In() { }
	public void Check_All() { }
	public void Level_Index(int index) { }
	public void Show_Leaderboard(int level_index) { }
	public void Show_Achievements() { }
	public void Check_Achievements() { }
}
