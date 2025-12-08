using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleEffectManager : MonoBehaviour
{
    [Header("Particle Effects")]
    public ParticleSystem confettiParticle;
    public ParticleSystem screwRemoveParticle;
    
    [Header("Settings")]
    public float confettiDuration = 3f;
    public Vector3 confettiOffset = new Vector3(0, 5, 0);
    
    private Camera mainCamera;
    
    private void Start()
    {
        mainCamera = Camera.main;
    }
    
    public void PlayConfetti()
    {
        if (confettiParticle != null)
        {
            // Position the confetti in front of the camera
            Vector3 position = mainCamera.transform.position + mainCamera.transform.forward * 2 + confettiOffset;
            
            // Create and play the particle
            ParticleSystem confetti = Instantiate(confettiParticle, position, Quaternion.identity);
            confetti.Play();
            
            // Destroy after duration
            Destroy(confetti.gameObject, confettiDuration);
        }
    }
    
    public void PlayScrewRemoveEffect(Vector3 position,Color color)
    {
        
        if (screwRemoveParticle != null)
        {
            // Create and play the particle
            ParticleSystem effect = Instantiate(screwRemoveParticle, position, Quaternion.identity);

            // 获取GameObject的Renderer组件
            ParticleSystem renderer = screwRemoveParticle.GetComponent<ParticleSystem>();
            if (renderer != null)
            {
                // 修改Material的颜色属性
                var renderMain = renderer.main;
                renderMain.startColor = color; // 红色，完全不透明
            }

            var main = effect.main;

            main.startColor = color;

            effect.Play();
            
            // Destroy after duration
            float duration = effect.main.duration + effect.main.startLifetime.constantMax;
            Destroy(effect.gameObject, duration);
        }
    }
}
