using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer  _levelBounds;
    [SerializeField]
    private Camera          _camera;

    private void Awake()
    {
        FitToLevel();
    }

    public void FitToLevel()
    {
        if (_levelBounds == null)
        {
            Debug.LogError("LevelBounds is null");
            return;
        }

        Bounds bounds = _levelBounds.bounds;
        float levelWidth = bounds.size.x;
        float levelHeight = bounds.size.y;

        float screenAspect = (float)Screen.width / Screen.height;
        float levelAspect = levelWidth / levelHeight;

        if (screenAspect > levelAspect)
        {
            _camera.orthographicSize = (bounds.size.y / 2);
        }
        else
        {
            _camera.orthographicSize = ((bounds.size.x / screenAspect) / 2);
        }


        _camera.transform.position = new Vector3(
            bounds.center.x,
            bounds.center.y,
            _camera.transform.position.z
        );
    }
}
