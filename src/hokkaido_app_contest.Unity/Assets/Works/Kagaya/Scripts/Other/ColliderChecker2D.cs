using UnityEngine;
using UnityEngine.Events;

public class ColliderChecker2D : MonoBehaviour {
    public UnityEvent<GameObject, Collision2D> onColliderEnter2D;
    public UnityEvent<GameObject, Collision2D> onColliderExit2D;
    public UnityEvent<GameObject, Collider2D> onTriggerEnter2D;
    public UnityEvent<GameObject, Collider2D> onTriggerStay2D;
    public UnityEvent<GameObject, Collider2D> onTriggerExit2D;

    private void OnCollisionEnter2D(Collision2D collision) {
        onColliderEnter2D?.Invoke(this.gameObject, collision);
    }

    private void OnCollisionExit2D(Collision2D collision) {
        onColliderExit2D?.Invoke(this.gameObject, collision);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        onTriggerEnter2D?.Invoke(this.gameObject, other);
    }

    private void OnTriggerStay2D(Collider2D other) {
        onTriggerStay2D?.Invoke(this.gameObject, other);
    }

    private void OnTriggerExit2D(Collider2D other) {
        onTriggerExit2D?.Invoke(this.gameObject, other);
    }
}
