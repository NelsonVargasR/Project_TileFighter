using UnityEngine;

public class TutorialDummy : EnemyBase
{
    public AudioClip _hitSound;
    public AudioClip _dieSound;

    private AudioSource _audio;

    protected override void Awake()
    {
        base.Awake();
        GameObject soundObj = GameObject.Find("SoundSources/DummyAudio");

        if (soundObj != null)
        {
            _audio = soundObj.GetComponent<AudioSource>();
        }

        if (_audio == null)
        {
            Debug.LogError("DummyAudio AudioSource not found at SoundSources/DummyAudio");
        }
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);

        if (_audio && _hitSound)
            _audio.PlayOneShot(_hitSound);

        Debug.Log("Dummy specific reaction");
    }

    protected override void Die()
    {
        if (_audio && _dieSound)
            _audio.PlayOneShot(_dieSound);

        Debug.Log("Dummy destroyed");

        GridManager.Instance?.Unregister(_gridPos);
        EnemyManager.Instance?.OnEnemyDied(gameObject, _gridPos);

        ProgressManager.Instance?.CompleteTutorial();
        
        GameManager01.Instance?.LevelWin();
    }
}