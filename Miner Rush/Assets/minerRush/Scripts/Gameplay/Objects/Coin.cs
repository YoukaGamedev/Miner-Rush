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
    public class Coin : CustomGameObject
    {
        //Componenets
        public GameObject particleCoinCollect;

        #region Standart system methods

        public override void Start()
        {
            base.Start();
        }

        #endregion

        /// <summary>
        /// Call this when you collect coin
        /// </summary>
        public void Collect()
        {
            gameController.IncreaseCoindBy(1);
            CreateParticleCoinCollect();
            Destroy(gameObject);
        }

        public void CreateParticleCoinCollect()
        {
            GameObject particle = GameObject.Instantiate(particleCoinCollect);
            particle.transform.position = transform.position;
            particle.transform.localScale = Vector3.one;
        }
    }
}