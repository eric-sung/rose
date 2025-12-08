using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrewRod : MonoBehaviour
{
    [Header("Rod Settings")]
    public int rodId;
    public int maxScrews;
    public float screwSpacing = 0f;
    public bool isFunMode = false;

    [Header("Screw Rod Properties")]
    public int colorIndex;
    public string colorName;
    public Color screwRodColor;
    
    [Header("References")]
    private List<Screw> screws = new List<Screw>();
    private MeshRenderer rodRenderer;
    
    private void Awake()
    {
        rodRenderer = GetComponent<MeshRenderer>();
    }
    
    public void Initialize(int id, int maxScrewCount,int colorIndex, Color color, string name)
    {
        rodId = id;
        maxScrews = maxScrewCount;

        if (color != null){
            screwRodColor = color;
        }
        colorIndex = colorIndex;
        colorName = name;
        
        // Set name for easier debugging
        gameObject.name = "ScrewRod_" + id;
    }
    
    public void AddScrew(Screw screw, int position)
    {
        if (position >= maxScrews)
        {
            Debug.LogError("Cannot add screw at position " + position + ". Max is " + maxScrews);
            return;
        }
        
        // Ensure our list has enough capacity
        while (screws.Count <= position)
        {
            screws.Add(null);
        }
        
        // Add the screw to our list
        screws[position] = screw;
        
        // Set the screw's parent to this rod
        screw.transform.SetParent(transform);
        
        // Position the screw on the rod
        PositionScrew(screw, position);
        
        // Set the screw's rod reference
        screw.SetRod(this);
        
        // In fun mode, hide screws except the top one
        if (isFunMode && position > 0)
        {
            screw.SetVisible(true);
            screw.SetFunVisible(false);
        }
    }
    
    private void PositionScrew(Screw screw, int position)
    {
        // Position the screw on the rod (vertically stacked)
        float yPosition = position * screwSpacing;
        // Debug.Log("yPosition: " + yPosition);
        screw.transform.localPosition = new Vector3(0, yPosition, 0);
        
        // Set rotation (screws face upward)
        screw.transform.localRotation = Quaternion.identity;
    }
    
    public bool CanAddScrew(Screw screw)
    {
        // Check if we have room for more screws
        if (screws.Count >= maxScrews)
        {
            return false;
        }
        
        // If we have screws, check if the top screw matches the color
        if (screws.Count > 0)
        {
            Screw topScrew = GetTopScrew();
            if (topScrew != null && topScrew.GetColorIndex() != screw.GetColorIndex())
            {
                return false;
            }
        }
        
        return true;
    }
    
    public Screw GetTopScrew()
    {
        // Find the highest non-null screw
        for (int i = screws.Count - 1; i >= 0; i--)
        {
            if (screws[i] != null)
            {
                return screws[i];
            }
        }
        
        return null;
    }
    
    public Screw RemoveTopScrew()
    {
        // Find the highest non-null screw and remove it
        for (int i = screws.Count - 1; i >= 0; i--)
        {
            if (screws[i] != null)
            {
                Screw screw = screws[i];
                screws[i] = null;
                
                // If in fun mode, reveal the next screw
                if (isFunMode && i > 0 && screws[i-1] != null)
                {
                    screws[i-1].SetVisible(true);
                    screws[i-1].SetFunVisible(false);
                }
                
                return screw;
            }
        }
        
        return null;
    }
    
    public bool AreScrewsSameColor()
    {
        int colorIndex = -1;
        bool hasScrew = false;
        
        // Check if all screws have the same color
        foreach (Screw screw in screws)
        {
            if (screw != null)
            {
                if (!hasScrew)
                {
                    // First screw, set the color to match
                    colorIndex = screw.GetColorIndex();
                    hasScrew = true;
                }
                else if (screw.GetColorIndex() != colorIndex)
                {
                    // Found a screw with a different color
                    return false;
                }
            }
        }
        
        // If we have no screws, it's technically "same color" (empty)
        return true;
    }

    public bool IsRodComplete(){
        return GetScrewCount() == maxScrews&& AreScrewsSameColor();
    }
    
    public int GetScrewCount()
    {
        int count = 0;
        foreach (Screw screw in screws)
        {
            if (screw != null)
            {
                count++;
            }
        }
        return count;
    }
    
    public void SetFunMode(bool funMode)
    {
        isFunMode = funMode;
        
        // Hide all screws except the top one
        if (funMode)
        {
            bool foundTop = false;
            for (int i = screws.Count - 1; i >= 0; i--)
            {
                if (screws[i] != null)
                {
                    if (!foundTop)
                    {
                        screws[i].SetVisible(true);
                        screws[i].SetFunVisible(false);
                        foundTop = true;
                    }
                    else
                    {
                        screws[i].SetVisible(true);
                        screws[i].SetFunVisible(true);
                    }
                }
            }
        }
        else
        {
            // Show all screws
            foreach (Screw screw in screws)
            {
                if (screw != null)
                {
                    screw.SetVisible(true);
                }
            }
        }
    }
    
    public List<Screw> GetScrews()
    {
        return screws;
    }

    public int GetColorIndex()
    {
        return colorIndex;
    }
    
    public Color GetColor()
    {
        return screwRodColor;
    }
    
    public string GetColorName()
    {
        return colorName;
    }
}
