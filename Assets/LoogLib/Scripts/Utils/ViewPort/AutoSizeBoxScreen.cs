using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace LoogLib.Utils
{

    public class AutoSizeBoxScreen : ViewSizeChange
    {
        public float colDepth = 4f;
        public float zPosition = 0f;

        public float extraDistance = 0f;
        private Vector2 screenSize;
        private Transform topCollider;
        private Transform bottomCollider;
        private Transform leftCollider;
        private Transform rightCollider;
        private Vector3 cameraPos;
        // Use this for initialization
        void Start()
        {
            CreateColliderWall();
        }
        public override void UpdateViewSize(Vector2 expectViewSize)
        {
            base.UpdateViewSize(expectViewSize);
            PositionWall(expectViewSize);
        }
        [Button]
        private void PositionWall(Vector2 expectViewSize)
        {
            if (rightCollider == null) return;
            var width = expectViewSize.x / 2f;
            var height = expectViewSize.y / 2f;

            // Debug.Log($"{screenSize}/{Camera.main.gameObject.name}/{Screen.width}/{Screen.height}/{width}/{height}/{aspect}");

            //Change our scale and positions to match the edges of the screen...   
            rightCollider.localScale = new Vector3(colDepth, (height + extraDistance) * 2, colDepth);
            rightCollider.position = new Vector3(cameraPos.x + width + extraDistance + (rightCollider.localScale.x * 0.5f), cameraPos.y, zPosition);

            leftCollider.localScale = new Vector3(colDepth, (height + extraDistance) * 2, colDepth);
            leftCollider.position = new Vector3(cameraPos.x - width - extraDistance - (leftCollider.localScale.x * 0.5f), cameraPos.y, zPosition);

            topCollider.localScale = new Vector3((width + extraDistance) * 2, colDepth, colDepth);
            topCollider.position = new Vector3(cameraPos.x, cameraPos.y + height + extraDistance + (topCollider.localScale.y * 0.5f), zPosition);

            bottomCollider.localScale = new Vector3((width + extraDistance) * 2, colDepth, colDepth);
            bottomCollider.position = new Vector3(cameraPos.x, cameraPos.y - height - extraDistance - (bottomCollider.localScale.y * 0.5f), zPosition);
        }

        private void CreateColliderWall()
        {

            if (topCollider != null)
                Destroy(topCollider.gameObject);
            if (bottomCollider != null)
                Destroy(bottomCollider.gameObject);
            if (rightCollider != null)
                Destroy(rightCollider.gameObject);
            if (leftCollider != null)
                Destroy(leftCollider.gameObject);


            //Generate our empty objects
            topCollider = new GameObject().transform;
            bottomCollider = new GameObject().transform;
            rightCollider = new GameObject().transform;
            leftCollider = new GameObject().transform;

            //Name our objects 
            topCollider.name = "NAME_WALL_TOP";
            bottomCollider.name = "NAME_WALL_BOTTOM";
            rightCollider.name = "NAME_WALL_RIGHT";
            leftCollider.name = "NAME_WALL_LEFT";


            //tag our objects 
            topCollider.tag = "World";
            bottomCollider.tag = "World";
            rightCollider.tag = "World";
            leftCollider.tag = "World";
            //tag our objects 
            topCollider.gameObject.layer = LayerMask.NameToLayer("Wall");
            bottomCollider.gameObject.layer = LayerMask.NameToLayer("Wall");
            rightCollider.gameObject.layer = LayerMask.NameToLayer("Wall");
            leftCollider.gameObject.layer = LayerMask.NameToLayer("Wall");

            //Add the colliders
            topCollider.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            bottomCollider.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            rightCollider.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            leftCollider.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
            //Make them the child of whatever object this script is on, preferably on the Camera so the objects move with the camera without extra scripting
            topCollider.parent = transform;
            bottomCollider.parent = transform;
            rightCollider.parent = transform;
            leftCollider.parent = transform;


            //Generate world space point information for position and scale calculations
            cameraPos = Camera.main.transform.position;
            screenSize.x = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0, 0)), Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, 0))) * 0.5f;
            screenSize.y = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0, 0)), Camera.main.ScreenToWorldPoint(new Vector2(0, Screen.height))) * 0.5f;

            var orthographicSize = Camera.main.orthographicSize;
            var aspect = Camera.main.aspect;
            var width = orthographicSize * aspect;
            var height = orthographicSize;
            PositionWall(new Vector2(width, height));

        }
    }

}