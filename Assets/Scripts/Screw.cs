using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screw : MonoBehaviour
{
    [Header("Screw Properties")]
    public int colorIndex;
    public string colorName;
    public Color screwColor;
    public Color funModeColor = new Color(0, 0, 0);
    
    [Header("References")]
    private MeshRenderer meshRenderer;
    private ScrewRod currentRod;
    private bool isSelected = false;
    private bool isVisible = true;

    private Vector3 originPostion;
    
    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }
    
    public void Initialize(int index, Color color, string name)
    {
        colorIndex = index;
        screwColor = color;
        colorName = name;
        
        // Set material color
        if (meshRenderer != null)
        {
            Material material = new Material(meshRenderer.material);
            material.color = color;
            meshRenderer.material = material;
        }
        
        // Set name for easier debugging
        gameObject.name = "Screw_" + colorName;
    }
    
    public void SetRod(ScrewRod rod)
    {
        currentRod = rod;
    }
    
    public ScrewRod GetRod()
    {
        return currentRod;
    }
    
    public int GetColorIndex()
    {
        return colorIndex;
    }
    
    public Color GetColor()
    {
        return screwColor;
    }
    
    public string GetColorName()
    {
        return colorName;
    }

    public void SetPositionTopToRod(bool selected){
        Debug.Log("Set Position Top To Rod: " + selected);
        if (selected){
            this.transform.position += Vector3.up;
        }else{
            this.transform.position += Vector3.down;
        }
    }
    
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        
        // Visual feedback for selection
        if (meshRenderer != null)
        {
            if (selected)
            {
                // Highlight the screw (e.g., make it brighter)
                meshRenderer.material.SetColor("_EmissionColor", screwColor * 0.5f);
                meshRenderer.material.EnableKeyword("_EMISSION");
                
            }
            else
            {
                // Remove highlight
                meshRenderer.material.DisableKeyword("_EMISSION");
                
            }
        }
    }
    
    public bool IsSelected()
    {
        return isSelected;
    }
    
    public void SetVisible(bool visible)
    {
        isVisible = visible;
        
        // Show/hide the screw
        if (meshRenderer != null)
        {
            meshRenderer.enabled = visible;
        }
        
        // Disable collider if not visible
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = visible;
        }
    }

    public void SetFunVisible(bool visible)
    {
        // isVisible = visible;
        
        // Show/hide the screw
        // if (meshRenderer != null)
        // {
        //     meshRenderer.enabled = visible;
        // }
        
        // Disable collider if not visible
        // Collider collider = GetComponent<Collider>();
        // if (collider != null)
        // {
        //     collider.enabled = visible;
        // }
        Color nowColor = funModeColor;
        if (!visible){
            nowColor = screwColor;
        }

        if (meshRenderer != null)
        {
            Material material = new Material(meshRenderer.material);
            material.color = nowColor;
            meshRenderer.material = material;
        }

    }
    
    public bool IsVisible()
    {
        return isVisible;
    }
    
    // Check if this screw can be moved to the target rod
    public bool CanMoveTo(ScrewRod targetRod)
    {
        // Can't move to the same rod
        if (targetRod == currentRod)
        {
            return false;
        }
        
        // Check if this is the top screw on its rod
        if (currentRod.GetTopScrew() != this)
        {
            return false;
        }
        
        // Check if the target rod can accept this screw
        return targetRod.CanAddScrew(this);
    }
    
    // Get all adjacent screws of the same color
    public List<Screw> GetAdjacentSameColorScrews()
    {
        List<Screw> result = new List<Screw>();
        result.Add(this); // Include self
        
        // Get all screws on the current rod
        List<Screw> rodScrews = currentRod.GetScrews();
        
        // Find the index of this screw
        int myIndex = rodScrews.IndexOf(this);
        if (myIndex == -1)
        {
            Debug.LogError("Screw not found in its own rod!");
            return result;
        }
        
        // Check screws above this one
        for (int i = myIndex + 1; i < rodScrews.Count; i++)
        {
            Screw screw = rodScrews[i];
            if (screw != null && screw.GetColorIndex() == colorIndex)
            {
                result.Add(screw);
            }
            else
            {
                break; // Stop at first non-matching screw
            }
        }
        
        // Check screws below this one
        for (int i = myIndex - 1; i >= 0; i--)
        {
            Screw screw = rodScrews[i];
            if (screw != null && screw.GetColorIndex() == colorIndex)
            {
                result.Add(screw);
            }
            else
            {
                break; // Stop at first non-matching screw
            }
        }
        
        return result;
    }

    public void SetOriginPostion(){
        Debug.Log("Set Current originPostion: " + originPostion);
        if (originPostion == Vector3.zero){
            originPostion = this.transform.position;
        } 
        Debug.Log("Set Current originPostion: " + originPostion);
    }

     public void ResetOriginPostion(){
        Debug.Log("Reset Current originPostion: " + originPostion);
        if (originPostion != Vector3.zero){
            this.transform.position = originPostion;
        }
        Debug.Log("Reset Current originPostion: " + this.transform.position);
    }
}
