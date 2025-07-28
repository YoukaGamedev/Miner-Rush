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
    public class SoundPlayingInterface : MonoBehaviour
    {
        //Objects
        private SoundsController soundsController;

        #region Standart system methods

        // Start is called before the first frame update
        void Start()
        {
            //Get objects
            soundsController = SoundsController.Instance;
        }

        #endregion

        #region Playing sounds

        public void PlaySoundButtonClick()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.ButtonClick);
        }

        public void PlaySoundSwitch()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.Switch);
        }

        public void PlaySoundCoin()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.Coin);
        }

        public void PlaySoundPoint()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.Point);
        }

        public void PlaySoundSmash1()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.Smash1);
        }

        public void PlaySoundSmash2()
        {
            if (soundsController != null)
                soundsController.Play(SoundsController.SoundName.Smash2);
        }

        #endregion
    }
}