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
    public class CellLeaderboard : MonoBehaviour
    {
        //Components
        private Text textPosition;
        private Text textName;
        private Text textValue;
        private Transform separator;

        //Values
        [HideInInspector]
        public float height;

        #region Standart system methods

        private void Awake()
        {
            //Get components
            textPosition = transform.Find("TextPosition").GetComponent<Text>();
            textName = transform.Find("TextName").GetComponent<Text>();
            textValue = transform.Find("TextValue").GetComponent<Text>();
            separator = transform.Find("Separator");

            //Get values
            height = GetComponent<RectTransform>().rect.height;
        }

        #endregion

        public void SetTextPosition(string position, string name, string value)
        {
            textPosition.text = position;
            textName.text = name;
            textValue.text = value;
        }

        public void HideSeparator()
        {
            separator.gameObject.SetActive(false);
        }
    }
}