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

using UnityEngine;

namespace TinyStudio
{
    public class ShareController : MonoBehaviour
    {

        //Values
        private string subject = "";
        public string appLink = "http://bit.ly/taptapstudio"; //Recomend to use short link

        #region Standart system methods

        private void Start()
        {
            //Find components
            subject = Application.productName;
        }

        #endregion

        /// <summary>
        /// Call to share current predication.
        /// Call this method only at MainScene with worked HoroscopeController.
        /// </summary>
        public void Share()
        {
            string textToShare = "Beat my  score: " + CustomPlayerPrefs.GetInt("highScore").ToString() + appLink;
            new NativeShare().SetSubject(subject).SetText(textToShare).Share();
        }
    }
}