using TMPro;
using UnityEngine;

public class UserInterfaceHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private GameObject _player;
    [SerializeField]
    private Vector3 _playerStartPosition = Vector3.zero;
    [SerializeField]
    private GameObject _menuUI;
    [SerializeField]
    private TextMeshProUGUI _scoreText,_bestScoreText;

    private PlayerController _playerController;
    private int _besrScore = 0;

    private void Start()
    {
        _playerController = _player.GetComponent<PlayerController>();


    }
    private void Update()
    {
        _scoreText.text = _playerController.Score.ToString();
        if (_playerController.Score > _besrScore)
        {
            _besrScore = _playerController.Score;
            _bestScoreText.text = _besrScore.ToString();
        }
    }
    public void onStartPressed()
    {

        _player.SetActive(true);
        _player.transform.position = _playerStartPosition;
        _menuUI.SetActive(false);
    }
}
