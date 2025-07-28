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
using UnityEngine.UI;

namespace TinyStudio
{
    public class StoreController : MonoBehaviour
    {
        //Components
        private SkinHolder skinHolder; //This is singletone object initialised in LaunchScene
        private Canvas canvas;
        private AllertMessageController canvasAllert;

        //Values
        public GameObject skinIndicator;
        private SkinStoreIndicator currentIndicator;

        public enum Allert
        {
            PurchaseSuccess, PurchaseFailed
        }

        private SkinStoreIndicator[] indicators;

        #region Standart system methods

        void Start()
        {
            //Get components
            skinHolder = GameObject.Find("SkinHolder").GetComponent<SkinHolder>();
            canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
            canvasAllert = GetComponent<AllertMessageController>();

            //Prepare scene
            canvasAllert.Hide();
            skinHolder.LoadStates();

            CreateIndicators();
            GetCurrentIndicator();
        }

        #endregion

        #region Work with indicators

        public void CreateIndicators()
        {
            indicators = new SkinStoreIndicator[skinHolder.skins.Length];

            for (int i = 0; i < skinHolder.skins.Length; i++)
            {
                GameObject indicator = GameObject.Instantiate(skinIndicator);
                indicator.transform.SetParent(canvas.transform);
                indicator.GetComponent<RectTransform>().localScale = Vector3.one;
                indicator.GetComponent<SkinStoreIndicator>().LoadSkin(skinHolder.skins[i]);

                indicators[i] = indicator.GetComponent<SkinStoreIndicator>();

            }
        }

        public void RefreshIndicators()
        {
            for (int i = 0; i < indicators.Length; i++)
                indicators[i].RefreshState();
        }

        #endregion

        #region Interface

        public void SkinNext()
        {
            ChangePickedSkinToPositive(true);
        }

        public void SkinPrevious()
        {
            ChangePickedSkinToPositive(false);
        }

        private void ChangePickedSkinToPositive(bool positive)
        {
            int idPicked = CustomPlayerPrefs.GetInt("storeSkin_Picked", 1);
            idPicked += positive ? 1 : -1;

            if (idPicked <= 0)
                idPicked = skinHolder.skins.Length;
            if (idPicked > skinHolder.skins.Length)
                idPicked = 1;

            CustomPlayerPrefs.SetInt("storeSkin_Picked", idPicked);
            GetCurrentIndicator();
        }

        private void GetCurrentIndicator()
        {
            int idPicked = CustomPlayerPrefs.GetInt("storeSkin_Picked", 1);
            currentIndicator = indicators[idPicked - 1];
        }

        public void SkinSelect()
        {
            currentIndicator.Select();
        }

        #endregion

        #region Allerts

        public void AllertShow(Allert allert)
        {
            switch (allert)
            {
                case Allert.PurchaseFailed:
                    canvasAllert.ShowWithTitle("Failed", "Not enough coins");
                    break;
                case Allert.PurchaseSuccess:
                    canvasAllert.ShowWithTitle("Done", "You have a new skin");
                    break;
            }
        }

        public void AllertHide()
        {
            canvasAllert.Hide();
        }

        #endregion
    }
}