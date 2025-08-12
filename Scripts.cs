using UnityEngine;
using UnityEngine.UI;

public class AdjustLineWidth : MonoBehaviour
{
    public Pen penController; // Reference to the PenController script
    public Scrollbar scrollbar; // Reference to the UI scrollbar

    // Method to handle the scrollbar's value change event
    public void OnScrollbarValueChanged()
    {
        // Check if the penController reference is valid
        if (penController != null && scrollbar != null)
        {
            // Update the line width variable in the penController script with the scrollbar value
            penController.lineWidth = scrollbar.value*0.1f;
        }
        else
        {
            Debug.LogWarning("PenController or scrollbar reference is not set!");
        }
    }
}


//--------------------------------------------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

public class Black : MonoBehaviour
{
    public Material materialToChange; // Reference to the material whose color will be changed
    public Color newColor = Color.black; // New color set to black

    // Method to handle the button click event
    public void OnButtonClick()
    {
        // Check if the material reference is valid
        if (materialToChange != null)
        {
            // Change the color of the material
            materialToChange.color = newColor;
        }
        else
        {
            Debug.LogWarning("Material reference is not set!");
        }
    }
}

//--------------------------------------------------------------------------------------------------------------

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

public class Pen : MonoBehaviour
{
    public Material material;
    public Color penColor; // Default pen color
    public float lineWidth = 0.1f; // Width of the line drawn
    public GameObject linePrefab; // Prefab for the line segments

    private XRGrabInteractable grabInteractable;
    private bool isDrawing = false;
    private Vector3 lastPos; // Last position of the pen
    private GameObject currentLine; // Current line segment GameObject
    private LineRenderer currentLineRenderer; // LineRenderer component of the current line segment

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.onSelectEntered.AddListener(OnGrab);
        grabInteractable.onSelectExited.AddListener(OnRelease);
    }

    void Update()
    {
        penColor = material.color;
        // Check if the pen is grabbed and the trigger button is pressed
        if (isDrawing && Input.GetAxis("Oculus_CrossPlatform_SecondaryIndexTrigger") > 0.1f)
        {
            Vector3 currentPos = transform.position; // Current position of the pen

            // If not drawing a line yet, create a new line segment
            if (currentLine == null)
            {
                CreateNewLine();
                lastPos = currentPos;
            }
            else
            {
                // Draw line from last position to current position
                currentLineRenderer.positionCount++;
                currentLineRenderer.SetPosition(currentLineRenderer.positionCount - 1, currentPos);
            }
        }
        else
        {
            // If drawing was stopped, clear the current line
            if (currentLine != null)
            {
                currentLine = null;
                currentLineRenderer = null;
            }
        }
    }

    void CreateNewLine()
    {
        // Instantiate a new line segment GameObject from the prefab
        currentLine = Instantiate(linePrefab, transform.position, Quaternion.identity);
        currentLine.transform.SetParent(transform); // Set the pen as the parent
        currentLineRenderer = currentLine.GetComponent<LineRenderer>();

        // Set the width of the line
        currentLineRenderer.startWidth = lineWidth;
        currentLineRenderer.endWidth = lineWidth;

        // Set the material of the LineRenderer to a standard material with the desired color
        Material lineMaterial = new Material(Shader.Find("Standard"));
        lineMaterial.color = penColor;
        currentLineRenderer.material = lineMaterial;

        // Set the initial position of the line (just one point for now)
        currentLineRenderer.positionCount = 1;
        currentLineRenderer.SetPosition(0, transform.position);
    }

    // Called when the pen is grabbed
    private void OnGrab(XRBaseInteractor interactor)
    {
        isDrawing = true;
    }

    // Called when the pen is released
    private void OnRelease(XRBaseInteractor interactor)
    {
        isDrawing = false;
    }
}


//--------------------------------------------------------------------------------------------------------------

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
   public void StartBtn()
    {
        SceneManager.LoadScene("SketchScene");
    }
}

