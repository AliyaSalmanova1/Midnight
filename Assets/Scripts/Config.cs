using System.Collections.Generic;

namespace Assets.Scripts
{

    //this gives scripts a short route to the scene-wide settings object
    public static class Config
    {
        public static ConfigSingleton config = ConfigSingleton.instance;
        
    }

}
