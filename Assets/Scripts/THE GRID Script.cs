using System;
using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class THEGRIDScript : MonoBehaviour
{
    [Header("Funny cylindrical things")]
        [SerializeField] GameObject axis;
            GameObject[] axes;
        [SerializeField] GameObject big;
            GameObject[] bigsV; // V in the bigsV stands for Vertical
            [SerializeField] GameObject[] bigsH; // H in the bigsH stands for Horisontal
        [SerializeField] GameObject small;
            GameObject[] smallsV; // V in the smallsV stands for Vertical
            GameObject[] smallsH; // H in the smallsH stands for Horisontal
    [Header("Parameters of \"Funny cylindrical things\"")]
        [SerializeField] float axisDiametr = 1.0f;
        [SerializeField] float bigDiametr = 0.5f;
        [SerializeField] float smallDiametr = 0.3f;
        
        // For tests serialized beggining
        //[SerializeField] float scale = 1.0f;
        [SerializeField] float scaleV = 1.0f;
        [SerializeField] float scaleH = 1.0f;
        // For tests serialized ending
        [SerializeField] int targetBars = 3;
        [Tooltip("How many horizontal bars on one side should be")]
        [SerializeField] int[] step = {1, 2, 5};
        [Tooltip("Ask me in person how it works, because it is so bad i cant write about it")]
        [SerializeField] int loopSize = 10;
        [Tooltip("After what value steps repiat themself")]
        [SerializeField] int[] smallForEachStep = {5, 4, 5};
        int indOfCurrentHstep;
        int currentHLoop;
        int indOfCurrentVStep;
        int currentVLoop;
    [Header("Other staff")]
    Camera mainCamera;
    [SerializeField] float magickValue = 1;


    void Awake()
    {
        // Self explanatory
        mainCamera = Camera.main;

        // Creating axes as objects, 0 is X, 1 is Y
        axes = new GameObject[2];
        axes[0] = Instantiate(axis);
        axes[1] = Instantiate(axis);
        axes[0].transform.Rotate(new Vector3(0, 0, 90));

        bigsH = new GameObject[targetBars + 1];
        bigsV = new GameObject[0];

        smallsH = new GameObject[0];
        smallsV = new GameObject[0];

        for(int i = 0; i < bigsH.Length; i++)
        {
            bigsH[i] = Instantiate(big);
        }

        GridScaleUpdate();
        GridPosUpdate();
    }

    public void GridPosUpdate()
    {
        // Aquairing information
        // Parameters of camera is in Unity utits and NOT in pixels
        float cameraWidth = mainCamera.orthographicSize * (2 + magickValue);
        float cameraHight = mainCamera.orthographicSize * (2 + magickValue) / mainCamera.aspect;
        float cameraX = mainCamera.transform.position.x;
        float cameraY = mainCamera.transform.position.y;

        // Actualy doing something with that information
        // X
        axes[0].transform.position = new Vector3(cameraX, 0, 0);
        // Y
        axes[1].transform.position = new Vector3(0, cameraY, 0);

        // Big
        // X
        for(int i = 0; i < bigsH.Length; i++)
        {
            bigsH[i].transform.position = new Vector3(((currentHLoop * loopSize) + (step[indOfCurrentHstep] * (i + 1))) * scaleH, cameraY, 0);
        }
    }

    public void GridScaleUpdate()
    {
        // Parameters of camera is in Unity utits and NOT in pixels
        float cameraWidth = mainCamera.orthographicSize * (2 + magickValue);
        float cameraHight = mainCamera.orthographicSize * (2 + magickValue) / mainCamera.aspect;
        float cameraWorkongWidth = cameraWidth / scaleH;

        axes[0].transform.localScale = new Vector3(axisDiametr, cameraWidth, axisDiametr);
        axes[1].transform.localScale = new Vector3(axisDiametr, cameraHight, axisDiametr);

        currentHLoop = 0;
        while(cameraWorkongWidth / 2 / targetBars > loopSize)
        {
            cameraWorkongWidth = cameraWorkongWidth / loopSize;
            currentHLoop++;
        }

        float[] diviation = new float[step.Length];
        float min = float.PositiveInfinity;
        int minInd = 0;
        for(int i = 0; i < step.Length; i++){
            diviation[i] = (cameraWorkongWidth / targetBars) - step[i];
            if(diviation[i] < min)
            {
                min = diviation[i];
                minInd = i;
            }
        }
        indOfCurrentHstep = minInd;

        if((targetBars + 1) * smallForEachStep[indOfCurrentHstep] > smallsH.Length){
            int div = (targetBars + 1) * smallForEachStep[indOfCurrentHstep] - smallsH.Length;
            Array.Resize(ref smallsH, (targetBars + 1) * smallForEachStep[indOfCurrentHstep]);
            for(int i = smallsH.Length - div; i < smallsH.Length; i++)
            {
                smallsH[i] = Instantiate(small);
            }
        }
        else if ((targetBars + 1) * smallForEachStep[indOfCurrentHstep] < smallsH.Length)
        {
            Array.Resize(ref smallsH, (targetBars + 1) * smallForEachStep[indOfCurrentHstep]);
        }

        return;

        // Im gonna kill myself
    }

    private void Update()
    {
        GridPosUpdate();
        GridScaleUpdate();
    }
}
