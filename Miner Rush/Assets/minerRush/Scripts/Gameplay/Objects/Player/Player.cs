/* 
 *       _______             _____ __            ___     
 *      /_  __(_)___  __  __/ ___// /___  ______/ (_)___ 
 *       / / / / __ \/ / / /\__ \/ __/ / / / __  / / __ \
 *      / / / / / / / /_/ /___/ / /_/ /_/ / /_/ / / /_/ /
 *     /_/ /_/_/ /_/\__, //____/\__/\__,_/\__,_/_/\____/ 
 *                 /____/                                
 *
 *      Created by Alice Vinnik in 2022.
 * 
 *      If you want to reskin, customization or development contact me. Im available to hire.
 *      Website: https://alicevinnik.wixsite.com/tinystudio
 *      Email: tinystudio.main@gmail.com
 *      
 *      Thanks for buying my codes.
 *      Have a nice day!
 *   
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TinyStudio
{
    public class Player : CustomGameObject
    {
        //Components
        private Rigidbody2D rigidbody2D;
        private ParticleSystem particleSystemExplosion;
        private ParticleSystem particleSystemBlockExplosion;

        //Values
        public bool isPressed = false;

        private float borderLeft;
        private float borderRight;

        private float moveToX = 0f;
        private float rotationAngle = 0f;

        #region Standart system methods

        public override void Start()
        {
            base.Start();

            rigidbody2D = GetComponent<Rigidbody2D>();
            particleSystemExplosion = transform.Find("ParticleExplosion").GetComponent<ParticleSystem>();
            particleSystemBlockExplosion = transform.Find("ParticleBlockExplosion").GetComponent<ParticleSystem>();

            borderLeft = gameValues.worldBorderLeft;
            borderRight = gameValues.worldBorderRight;
        }

        void Update()
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    isPressed = true;
                }
                if (touch.phase == TouchPhase.Moved)
                {
                    MakeInput(touch.position);
                }
                if (touch.phase == TouchPhase.Ended)
                {
                    rotationAngle = 0f;
                    isPressed = false;
                }

                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                isPressed = true;
            }
            if (isPressed)
            {
                MakeInput(Input.mousePosition);
            }
            if (Input.GetMouseButtonUp(0))
            {
                rotationAngle = 0f;
                isPressed = false;
            }
        }

        void FixedUpdate()
        {
            TryToMove();
        }

        void Kill()
        {
            if (gameController.isPlay)
            {
                CustomPlayerPrefs.SetBool("_isGameWin", false);

                particleSystemExplosion.Play();
                gameController.GameOver();
            }
        }

        void Win()
        {
            if (gameController.isPlay)
            {
                CustomPlayerPrefs.SetBool("_isGameWin", true);

                gameController.GameOver();
            }
        }

        #endregion

        #region Collision

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision != null)
            {
                GameObject collisionGameObject = collision.gameObject;
                if (collisionGameObject != null)
                {
                    switch (collision.transform.tag)
                    {
                        case "Block":
                            Block collisedBlock = collision.gameObject.GetComponent<Block>();
                            switch (collisedBlock.type)
                            {
                                case Block.Type.Coin:
                                    collisedBlock.Dig();
                                    break;
                                case Block.Type.Normal:
                                    collisedBlock.Dig();
                                    particleSystemBlockExplosion.Play();
                                    break;
                                case Block.Type.Rock:
                                    Kill();
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        #endregion

        #region Logic

        private void TryToMove()
        {
            if (gameController.isPlay)
            {
                rigidbody2D.linearVelocity = new Vector2(0, -gameValues.speedPlayer.value);

                transform.position = Vector3.MoveTowards(transform.position,
                    new Vector3(moveToX, transform.position.y, transform.position.z),
                    Time.fixedDeltaTime * gameValues.speedPlayer.value);

                transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
            }
            else
            {
                rigidbody2D.linearVelocity = Vector2.zero;
            }
        }

        public void MakeInput(Vector3 atPosition)
        {
            if (gameController.isPlay)
            {
                Vector3 positionInputAtWorld = Camera.main.ScreenToWorldPoint(atPosition);
                float distance = transform.position.x - positionInputAtWorld.x;

                rotationAngle = -(gameValues.playerAngle / gameValues.playerAtDistanceMax * distance);
                moveToX = positionInputAtWorld.x;
            }
        }

        #endregion
    }
}