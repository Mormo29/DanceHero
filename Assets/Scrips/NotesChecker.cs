using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
public class NotesChecker : MonoBehaviour
{
    [SerializeField]
    private string animationName = "Check";
    [SerializeField]
    private UnityEvent onNoteChecked;
    [SerializeField]
    private UnityEvent onNoteMissed;
    private Animator animator;
    private List<GameObject> activateNotes = new List<GameObject>();
    private void Awake()
    {
        animator = gameObject.GetComponent<Animator>();
    } 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Note"))
        {
            activateNotes.Add(collision.gameObject);
        }
    
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Note"))
        {
            if (activateNotes.Contains(collision.gameObject))
            {
                activateNotes.Remove(collision.gameObject);
            }
        }
    }
    public void Check()
    {
        animator.Play(animationName, 0, 0f);
        if (activateNotes.Count > 0)
        {
            onNoteChecked.Invoke();
            GameObject currentNote = activateNotes[0];
            if (currentNote != null)
            {
                activateNotes.RemoveAt(0);
                Destroy(currentNote);
            }
        }
        else
        {
            onNoteMissed.Invoke();
        }
    }

}
