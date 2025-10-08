using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ParticleButton : MonoBehaviour
{
    [SerializeField] private ParticleSystem _effect;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(_effect.Play);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(_effect.Play);
    }
}
