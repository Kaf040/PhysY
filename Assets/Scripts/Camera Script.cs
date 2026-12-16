using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    Camera selfCamera;
    [Header("Controls")]
    InputAction moveAction, scrollAction, mousePosAction, rkmAction;
    [SerializeField] float moveSpeed = 0.1f;
    [SerializeField] float scrollSpeed = 0.1f;
    [SerializeField] float powBase = 10.0f;
                     Vector2 previousMousePosition;
                     bool wasrkmpressed = false;
    [SerializeField] float currentZoom = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selfCamera = GetComponent<Camera>();

        moveAction = InputSystem.actions.FindAction("Move");
        scrollAction = InputSystem.actions.FindAction("Mouse Scroll");
        mousePosAction = InputSystem.actions.FindAction("Mouse Position");
        rkmAction = InputSystem.actions.FindAction("Right Mouse Button");
    }

    // Update is called once per frame
    void Update()
    {
        //Zoom
        Vector2 scrollValue = scrollAction.ReadValue<Vector2>();
        currentZoom -= scrollValue[1] * scrollSpeed;
        selfCamera.orthographicSize = Mathf.Pow(powBase, currentZoom);

        //Key movement
        Vector3 moveValue = moveAction.ReadValue<Vector2>();
        transform.Translate(moveValue * moveSpeed * Time.deltaTime * selfCamera.orthographicSize);

        //Mouse movement
        if (rkmAction.IsPressed() && wasrkmpressed)
        {
            Vector3 mousePosDiviation = mousePosAction.ReadValue<Vector2>() - previousMousePosition;
            previousMousePosition = mousePosAction.ReadValue<Vector2>();
            mousePosDiviation[0] = mousePosDiviation[0] * -1 / Screen.width * (selfCamera.orthographicSize * 2 * selfCamera.aspect);
            mousePosDiviation[1] = mousePosDiviation[1] * -1 / Screen.height * (selfCamera.orthographicSize * 2);
            //Mouse movement feels unright
            transform.Translate(mousePosDiviation);
        } else if (!wasrkmpressed)
        {
            previousMousePosition = mousePosAction.ReadValue<Vector2>();
            wasrkmpressed = true;
        } else
        {
            wasrkmpressed = false;
        }
    }
}
