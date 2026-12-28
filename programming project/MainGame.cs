using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using NAudio.Wave; //need use another software package called NAudio to play multiple sounds at the same time https://www.youtube.com/watch?v=H25axvygaUM

namespace programming_project
{
    public partial class MainGame : Form
    {

        public MainGame()
        {
            InitializeComponent();
        }

        static int spriteDirection = 0; //indicates if game sprite needs to rise or fall or stay still
                                        //valid values are -1, 1 or 0

        //SpriteUpDown is an enum and is a good way to group related values - such as the sprite direction
        //using an enum makes the code easier to read and maintain as you can use Up/Down instead of 1, -1, 0
        //when setting the sprite direction
        private enum SpriteUpDown
        {
            Up = -1,
            Down = 1,
            Stationary = 0
        }

        static int gravity = 10; //how fast the game sprite rises or falls
        static int obstacleSpeed = 15; //how fast the pipes move accross the screen

        static int playersScore = 0; //this will keep track of the player score

        int backgroundRestartPos = 0; //this will tell the paint event where to redraw the background as it scrolls.
                                      //It will be set to the form width when the game resizes

        //the below images are in pairs A and B.  as they cycle through as each one moves off screen
        Image Background0A; //0 - furthest away background image of sky
        Image Background0B;

        Image Background1A; //1 - next furthest away background image of clouds
        Image Background1B;

        Image Background2A; //2 - next furthest away background image of undetailed buildings
        Image Background2B;
         
        Image Background3A; //3 - next furthest away background image of detailed buildings
        Image Background3B;

        Image Background4A; //4 - closest background of road
        Image Background4B;

        //the below are images used to animate the game charachter
        Image sprite0; //sprite animation image 0
        Image sprite1; //sprite animation image 1
        Image sprite2; //sprite animation image 2
        
        Image spriteShow; //this is the current image that will be shown as the sprite is animated

        int spriteCurrent = 0; //0,1 or 2. This holds the value of the current sprite image being shown
                               //alternates between 0,1,2 as the image is cycled
            

        //The below are used to play sounds using NAudio.
        //The Soundplayer library only plays one sound at a time so cant be used reliably
        
        static WaveOutEvent outputDeviceMusic; //background music
        static AudioFileReader audioFileMusic;

        static WaveOutEvent outputDeviceCrash; //crash sound
        static AudioFileReader audioFileCrash;

        static WaveOutEvent outputDeviceScore; //score sound
        static AudioFileReader audioFileScore;

        //these variables are used to scroll the paralax background.
        //The X cordinate in the backround timer.
        //Each variable is X1 or X2 - X is the for the X/horizontal position
        //The number is the background layer - 0, 1, 2, 3 or 4
        
        //The below are the positions of the first image 
        float Background0X1 = 0f;
        float Background1X1 = 0f;
        float Background2X1 = 0f;
        float Background3X1 = 0f;
        float Background4X1 = 0f;

        //The below are the positions of the second image
        float Background0X2 = 0f;
        float Background1X2 = 0f;
        float Background2X2 = 0f;
        float Background3X2 = 0f;
        float Background4X2 = 0f;


        //this is where the game data will be saved - such as C:\Users\Raheemah\AppData\Roaming\FlappyLegends
        static String gameDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlappyLegends");
        
        //this is the highscore file. Path combine combines the gamefolder and the filename.
        //Highscores will be saved as xml, so name this .xml
        static String highScoreFile = Path.Combine(gameDataFolder, "HighScore.xml");

        //this is the highscore file. Path combine combines the gamefolder and the filename
        //GameSettings will be saved as xml, so name this .xml
        static String gameSettingsFile = Path.Combine(gameDataFolder, "GameSettings.xml");

        //this is a class - each class entry will hold the high score
        //I am using a class as there are two properties - the name and score, and a class is good for this
        //and can be saved and read from the HighScore.xml file as an XML 
        public class HighScores 
        {                       
            public string Name { get; set; }
            public int Score { get; set; }
        }

        //this is a list (like an array) of the HighScores class. It is a list to hold multiple highscores
        List<HighScores> highscoresList = new List<HighScores>(); 

        //this is a class - each class entry will hold the game settings
        //I am using a class to group the settings together and to allow them to be saved and read from an xml file 
        public class GameSettings 
        {                       
            public bool SoundOn { get; set; }
            public bool MusicOn { get; set; }
            public int GameSprite { get; set; }
        }

        //gameSettings is the instance of the class that will hold the actual value
        //unlike highscores, this does not need to be a list - however this does change the way the 
        //settings are saved as xml slightly
        static GameSettings gameSettings = new GameSettings();


        //There are 4 obstacles that continuously spawn in the game at random locations.
        //This is an array of the obstacles so similar code can be applied to each one in a loop
        PictureBox[] Obstacles = new PictureBox[4]; 

        //This is the random number generator that is used to randomise the respawn location of the obstacles
        //within a maximum and minimum limit
        Random rnd = new Random();  

        //The below two field are used through the code to determine the current size of the game window
        //these are set in ResizeWindows so they are changed when the screen is resized
        int formWidth = 0;
        int formHeight = 0;



        //This procedure is called automatically when the program starts and the form loads
        //its initialises all the game variables, including sound files, images and controls        
        private void Form1_Load(object sender, EventArgs e)
        {
            //need to set this so that the form can check if a space is pressed at anytime
            //otherwise the user would need to have focus on the correct game controls to move teh character
            this.KeyPreview = true; 

            //the blow loads in the images from the resources into image variables 
            Background0A = Properties.Resources.Background0;
            Background0B = Properties.Resources.Background0;

            Background1A = Properties.Resources.Background1;
            Background1B = Properties.Resources.Background1;

            Background2A = Properties.Resources.Background2;
            Background2B = Properties.Resources.Background2;

            Background3A = Properties.Resources.Background3;
            Background3B = Properties.Resources.Background3;

            Background4A = Properties.Resources.Background4;
            Background4B = Properties.Resources.Background4;

            //Load a background image for the menu option screens - all the background images are the same for consistency
            pnlCharacter.BackgroundImage = Properties.Resources.herobanner;
            pnlSound.BackgroundImage = Properties.Resources.herobanner;
            pnlCharacter.BackgroundImage = Properties.Resources.herobanner;
            pnlMainMenu.BackgroundImage = Properties.Resources.herobanner;

            //set the parent for the charcheter select images so that the correct background image shows in the transparent area
            //I need to set this so the picture box knows which panel to use to show through for the tansparent areas
            pbSpriteA.Parent = pnlCharacter;
            pbSpriteB.Parent = pnlCharacter;
            pbSpriteC.Parent = pnlCharacter;

            //Also i need to set the parent for all the panels
            pbSettings.Parent = pnlMainMenu;
            pbPlayGame.Parent = pnlMainMenu;
            

            //The imageSrite image png file has transparent background, need to set the parent to the background picture box
            //so the correct back image shows in the transparent area
            imgSprite.Parent = pbBackground;
            pbFloor.Parent = pbBackground;

            //populate the obstacle array with each of the obstacle pictureboxes
            Obstacles[0] = pbObstacleA; 
            Obstacles[1] = pbObstacleB; 
            Obstacles[2] = pbObstacleC; 
            Obstacles[3] = pbObstacleD; 

            //now loop through each obstacle, reset the parent and also set each obstacle so that it is off screen to the right.
            for (int i = 0; i < 4; i++)
            {
                Obstacles[i].Parent = pbBackground; //also set the obstacles to the same pbBackground as the sprite
                Obstacles[i].Left = 4000; //hide obstacles by moving them completely off screen when the game loads

                //I have chacnged how the images for the obstacles and sprite are drawn.
                //So, I can instead make the obstacle invisible so they dont show, but instead draw the obstacles and sprite in the paint event
                //Even when invisible, clash detection will still work. 
                Obstacles[i].Visible = false; 
            }
            
            //on load, disable the game and background timer so they are "paused" so the game is effectivly stopped on startup
            gameTimer.Enabled = false;
            backgroundTimer.Enabled = false;

            //set The game defaults - which will be over-ridden if there are any saved settings
            gameSettings.SoundOn = true;
            gameSettings.MusicOn = true;
            gameSettings.GameSprite = 1; //set the game sprite to the superman charachter at first

            //loads the last highscores from the game highscore file
            LoadScores(); 

            //first load the game settings if these exist            
            LoadSettings();

            //Set the game characther image based on users selection or default
            LoadGameSprite();            

            //Set the sound on/off images based on settings or defaults
            LoadSoundImages();

            //Resize game controls based on window size
            ResizeGameWindows();

            //start the game by showing the highscores table and start game button
            //also when showing bring to fron so it is shown
            pnlHighScore.Show();
            pnlHighScore.BringToFront();

            imgSprite.Visible = false; //Make the sprite invisible - but clash detection will still work. Instead, the sprite will be drawn when the background is painted at the same position of this pictrue box
            imgSprite.Top = formHeight + 500; //move the sprite on load off form so it doesnt draw;

            
            //initialise the music file to play throgh NAudio
            audioFileMusic = new AudioFileReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "music.wav"));
            outputDeviceMusic = new WaveOutEvent(); 
            outputDeviceMusic.Init(audioFileMusic);

            //initialise the crash sound file to play throgh NAudio
            audioFileCrash = new AudioFileReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.wav"));
            outputDeviceCrash = new WaveOutEvent(); 
            outputDeviceCrash.Init(audioFileCrash);

            //initialise the score sound file to play throgh NAudio
            outputDeviceScore = new WaveOutEvent();
            audioFileScore = new AudioFileReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "score.wav"));
            outputDeviceScore.Init(audioFileScore);
                        
            PlayAudioMusic(); //checks if music is enabled in settings as starts to play the music
        }

        //This procedure checks to see if sound effects and music is enabled
        //it then shows the relevent sound and music on/off image so the player knows the current state
        //as the player toggles the options this procedure is called to switch the image too.
        private void LoadSoundImages()
        {
            if (gameSettings.SoundOn == true)
            {
                pbSoundOnOff.Image = Properties.Resources.SoundEffectsOn;
            }
            else
            {
                pbSoundOnOff.Image = Properties.Resources.SoundEffectsOff;
            }

            if (gameSettings.MusicOn == true)
            {
                pbMusicOnOff.Image = Properties.Resources.MusicOn;
            }
            else
            {
                pbMusicOnOff.Image = Properties.Resources.MusicOff;
            }

        }

        //this sets the sprite image according to the users character selection
        //The three images used to animate the sprite are then loaded into the sprite0, sprite1 and sprite2 variables
        
        private void LoadGameSprite()
        {
            if (gameSettings.GameSprite == 1) { //checks which image to show according to the game setting
                sprite0 = Properties.Resources.SpriteA0; //sets the image for each sprite animate step
                sprite1 = Properties.Resources.SpriteA1;
                sprite2 = Properties.Resources.SpriteA2;
            }
            else if (gameSettings.GameSprite == 2)
            {
                sprite0 = Properties.Resources.SpriteB0;
                sprite1 = Properties.Resources.SpriteB1;
                sprite2 = Properties.Resources.SpriteB2;
            }
            else
            {
                sprite0 = Properties.Resources.SpriteC0;
                sprite1 = Properties.Resources.SpriteC1;
                sprite2 = Properties.Resources.SpriteC2;
            }
            
            spriteShow = sprite0; //The spriteShow is then set to the first image for the current character,
                                  //ready to be cycled as the image is animated            
        }


        //this proceudre saves the current high score list to the HighScores.xml file
        //it checks if the directory exists first and clears out any existing file data 
        //before writing the xml using the XmlSerializer.
        //XmlSerializer takes an object and converts it XML that can be written to the file
        private void SaveScores() // this writes the highscores into the highscores file in the games app folder
        {
            //first check if there is actually a high score to save
            if (highscoresList.Count.Equals(0))
            { 
                return; //if there are no scores then exit
            }
            
            //check if the gamefolder exists and if not, create it
            if (!Directory.Exists(gameDataFolder)) { 
                System.IO.Directory.CreateDirectory(gameDataFolder); //this will create the game data folder if needed
            }

            //I only want to save the top 5 scores to the file.
            //to do this, I first sort the highcores using the Score value 
            //I then take the top 5 after the list has been sorted
            //and finally reset the highscoresList to the new the top 5 list
            //https://stackoverflow.com/questions/3309188/how-to-sort-a-listt-by-a-property-in-the-object
            //https://stackoverflow.com/questions/319973/how-to-get-first-n-elements-of-a-list-in-c

            highscoresList = highscoresList.OrderByDescending(highScore => highScore.Score).Take(5).ToList();

            //this opens or creates the highscore file ready to be written to
            using (FileStream fs = new FileStream(highScoreFile, FileMode.OpenOrCreate)) 
            {
                XmlSerializer scoreXml = new XmlSerializer(typeof(List<HighScores>)); //this statement converts the high score list into xml
                
                //this clears and saved data in the file before saving new data https://stackoverflow.com/questions/4999988/clear-the-contents-of-a-file
                fs.SetLength(0); //I clear this as there was some corruption in the file where it was overriding existing data in the file

                scoreXml.Serialize(fs, highscoresList); //this statement writes the xml to the file using the highscorelist
            }
       
        }

        //This procedure loads the high scores saved by SaveScores()
        //I check if the file exists, and if it does and it has some data, I convert the xml back into the highScoreList
        //and finally I update the High Score table that is shown to the user 
        private void LoadScores()
        {

            if (!File.Exists(highScoreFile)) return; //check if the file exists


            //I open the file to read the file data https://learn.microsoft.com/en-us/dotnet/api/system.io.file.openread?view=net-7.0
            using (FileStream fs = File.OpenRead(highScoreFile)) 
            {
                //check to see if the file is not empty 
                if (fs.Length > 0) {
                    
                    //set the serializer so it knows what xml format is expected from the highscores list
                    XmlSerializer scoreXml = new XmlSerializer(typeof(List<HighScores>));

                    //convert the xml to a list of HighScores and save it to the highscoresList 
                    highscoresList = (List<HighScores>) scoreXml.Deserialize(fs);

                }
            }

            //finally, I update the scores shown to the user
            UpdateFormHighScores();            

        }

        //This procedure check if there are gameSettings to save and if there are it saves them as XML
        //It then check to see the folder for the file exists and if not it creates it
        //It then saves the game settings as xml to the GameSettings.Xml file
        private void SaveGameSettings() // this writes the highscores into the highscores file in the games app folder
        {

            //if there are no settings then exit - but there should be as I create this on form load!
            if (gameSettings is null)
            { 
                return;
            }

            if (!Directory.Exists(gameDataFolder)) //check if game data folder exists
            {
                System.IO.Directory.CreateDirectory(gameDataFolder); //if it doesnt, then this will create the game data folder 
            }


            //this opens or creates the highscore file ready to be written to
            using (FileStream fs = new FileStream(gameSettingsFile, FileMode.OpenOrCreate)) 
            {
                //the game settings is a single object so we need to save it to xml like this  https://learn.microsoft.com/en-us/troubleshoot/developer/visualstudio/csharp/language-compilers/serialize-object-xml
                XmlSerializer settingsXml = new XmlSerializer(gameSettings.GetType());

                //I clear any saved data in the file before saving new data to avoid file data corruption https://stackoverflow.com/questions/4999988/clear-the-contents-of-a-file
                fs.SetLength(0); 
                settingsXml.Serialize(fs, gameSettings); //this statement writes the xml to the file using the gameSettings variable
            }

        }


        //This procedure loads the game settings saved by SaveGameSettings()
        //I check if the file exists, and if it does and it has some data, I convert the xml back into the gameSettings
        private void LoadSettings()
        {
            //if files doesnt exist, then the user hasnt saved any settings so return
            if (!File.Exists(gameSettingsFile)) return;

            //I open the file for reading https://learn.microsoft.com/en-us/dotnet/api/system.io.file.openread?view=net-7.0
            using (FileStream fs = File.OpenRead(gameSettingsFile)) 
            {
                if (fs.Length > 0) //check if the file is not empty 
                {
                    //tells the program the xml layout we need based on the gameSettings
                    XmlSerializer settingsXml = new XmlSerializer(gameSettings.GetType());

                    //this coverts the xml read by FileStream to the gameSettings variable
                    gameSettings = (GameSettings) settingsXml.Deserialize(fs); 
                }
            }
        }

        private void UpdateFormHighScores()
        {
            //Takes the top 5 scores after sorting them in order of highest score
            //https://stackoverflow.com/questions/3309188/how-to-sort-a-listt-by-a-property-in-the-object
            //https://stackoverflow.com/questions/319973/how-to-get-first-n-elements-of-a-list-in-c

            highscoresList = highscoresList.OrderByDescending(highScore => highScore.Score).Take(5).ToList();
                                                                                                             
            Int16 Counter = 0; //I have a counter which will exit after 5 scores have been displayed
                               //I have named the controls lblHighScoreNameX and lblHighScoreX where X is a value 1 to 5
                               //Which meand I can find and update the label control in a loop

            foreach (HighScores highscore in highscoresList) //for each saved high score in the high score list, display it
            {
                Counter++; //use this counter to find the label controls used for the high score https://stackoverflow.com/questions/21818892/iterate-control-names-using-a-counter

                String name = "lblHighScoreName" + Counter;   //all the labels are named the same, just the counter is different
                if (pnlHighScore.Controls.ContainsKey(name))  //check that a name label with this counter exists
                {
                    var lblHighScoreName = pnlHighScore.Controls[name] as Label; //get a reference to the label control .Controls[name]
                    lblHighScoreName.Text = highscore.Name; //show the name 
                    lblHighScoreName.Visible = true; //make it visible - it is not visible by default
                }

                //This does the same as above with the name
                String score = "lblHighScore" + Counter; //all the labels are named the same, just the counter is different
                if (pnlHighScore.Controls.ContainsKey(score)) //check that a score label with this counter exists
                {
                    var lblHighScore = pnlHighScore.Controls[score] as Label; //get a reference to the label control using .Controls[name]
                    lblHighScore.Text = highscore.Score.ToString(); //convert to a string as label text is also a string
                    lblHighScore.Visible = true; //make it visible - it is not visible by default
                }

                if (Counter == 5) return; //when we have reahed the end, all 5 scores will have been showm, so exit
            }

        }

        //This called when the form loads or the window is resized
        //it resizes and positions the game toolbar and menu panels
        //it also resizes game background images according to the game window size
        private void ResizeGameWindows() {

            //set the formWidth and formHeigh variables
            //these are used when doing the resizing and also to know where to position obstacles
            formWidth = this.ClientSize.Width;            
            formHeight = this.ClientSize.Height;

            int toolBarHeight = 50; //this is the fixed height of the top toolbar
            int toolPanelTop = toolBarHeight + 1;  //this is used to poition the top location of other panels
                                                   //I add 1 pixel so panel doesnt overlap the top toolbar

            //this sets the poition for the top toolbar
            pnlToolbar.Left = 0;
            pnlToolbar.Top = 0;
            pnlToolbar.Height = toolBarHeight;
            pnlToolbar.Width = formWidth;

            //this sets the poition for the main menu to the center of the screen
            pnlMainMenu.Left = (formWidth / 2) - (pnlMainMenu.Width / 2); //this will center this window on the screen
            pnlMainMenu.Top = toolPanelTop;

            //this sets the poition and height/width for the main game panel, this fills the whole screen, exluding the toolbar
            pnlMainGame.Left = 0  ;
            pnlMainGame.Top = toolPanelTop;
            pnlMainGame.Width = formWidth;
            pnlMainGame.Height = formHeight - toolBarHeight;

            //this sets the poition and height/width for the background image, this fills the whole screen, exluding the toolbar
            pbBackground.Left = 0;
            pbBackground.Top = 0;
            pbBackground.Width = formWidth;
            pbBackground.Height = formHeight - toolBarHeight;

            //this sets the poition and height/width for the floor edge - set to 2 pixels to allow floor collision detection
            pbFloor.Height = 2;
            pbFloor.Left = 0;
            pbFloor.Width = formWidth;
            pbFloor.Top = pbBackground.Height - pbFloor.Height;

            //this set the charachter selection panel
            pnlCharacter.Left = (formWidth / 2) - (pnlCharacter.Width / 2); //this will center this window on the screen;
            pnlCharacter.Top = toolPanelTop;

            //this sets the sound menu panel
            pnlSound.Left = (formWidth / 2) - (pnlSound.Width / 2); //this will center this window on the screen;;
            pnlSound.Top = toolPanelTop;

            //this sets the high score panel, centerin it on the screen
            pnlHighScore.Top = ((formHeight) / 2) - (pnlHighScore.Height / 2); //this will center this window on the screen;
            pnlHighScore.Left = (formWidth / 2) - (pnlHighScore.Width / 2); // places the highscore in the middle of the page
            
            ResizeImages(); //this procedrue resizes the game background images according to the screen size

            backgroundRestartPos = formWidth - 1; //this sets the background restart position for when a background image wraps around
                                                  //after it goes off screen. I reduced by 1 pixel so no line shows between the two stitched images

            //Each initial layer is set to 0 so it fills the whole sreen
            Background0X1 = 0f; 
            Background1X1 = 0f; 
            Background2X1 = 0f;
            Background3X1 = 0f;
            Background4X1 = 0f;

            //Each secondary layer is set to be just after the initial layer image so it it "stitched" together
            Background0X2 = backgroundRestartPos;
            Background1X2 = backgroundRestartPos; 
            Background2X2 = backgroundRestartPos;
            Background3X2 = backgroundRestartPos;
            Background4X2 = backgroundRestartPos;

            //calling invdalidate and update forces the pbBackground paint event to fire
            //and also clears any content first before redrawing the new images at their positions
            pbBackground.Invalidate();
            pbBackground.Update();
        }

        //this procedure will resize each image according to the formWidth and the height of the background
        //I need to use pbBackground.Height as this already takes into account the toolbar height at the top of the screen
        private void ResizeImages()
        {

            //in each case below, I resize layer 1 and also set the new resized image to the second on in the same layer
            //the actual resizing is done in ResizeImage() by passing in a Size parameter
            //I always pass in the initial image Properties.Resources.Background to avoid too much distortion as the screen is resized

            Background0A = ResizeImage(Properties.Resources.Background0, new Size(formWidth, pbBackground.Height));
            Background0B = Background0A;

            Background1A = ResizeImage(Properties.Resources.Background1, new Size(formWidth, pbBackground.Height));
            Background1B = Background1A;

            Background2A = ResizeImage(Properties.Resources.Background2, new Size(formWidth, pbBackground.Height));
            Background2B = Background2A;

            Background3A = ResizeImage(Properties.Resources.Background3, new Size(formWidth, pbBackground.Height));
            Background3B = Background3A;

            Background4A = ResizeImage(Properties.Resources.Background4, new Size(formWidth, pbBackground.Height));
            Background4B = Background4A;
        }

        //this takes in an image and Size paramter and return an imaged that has been resized accordingly
        public static Image ResizeImage(Image imgToResize, Size size)
        {
                  return (Image) new Bitmap(imgToResize, size);
        }

        //this shows the options menu when the button is clicked
        private void btnOptions_Click(object sender, EventArgs e)
        {
            ShowOptions();
        }

        //This shows the options menu and also pauses the game by disabling the timers
        //I also remove any obstacles and teh sprite off the screen
        private void ShowOptions ()
        {
            imgSprite.Top = formHeight + 500; //move the game charachter off screen so the paint event will no longer show it
            
            for (int i = 0; i < 4; i++) //loop through all 4 obstacles
            {
                RepositionObstacleToRightOfScreen(Obstacles[i]); //Clear the screen of all obstacles by moving them to the far right
            }

            pbBackground.Invalidate(); // Invalidate the backgound so it is redrawn with game sprite and onstacles hidden

            //hide any other menu options that may be showing
            pnlSound.Hide();
            pnlCharacter.Hide();
            pnlHighScore.Hide();

            //show the main menu options screen
            pnlMainMenu.Show();
            pnlMainMenu.BringToFront();

            //pause the game by disabling the timers
            backgroundTimer.Enabled = false;
            gameTimer.Enabled = false;
        }
        
        //this hides the character menu and shows the main options menu
        private void characterSelection_Click(object sender, EventArgs e)
        {
            pnlCharacter.Show();
            pnlMainMenu.Hide();
            pnlCharacter.BringToFront();

        }

        //This hides the Sound menu and shows the main menu
        private void btnSoundContinue_Click(object sender, EventArgs e)
        {
            pnlSound.Hide();
            pnlMainMenu.Show();
            pnlMainMenu.BringToFront();
        }

        //This checks if the space bar key is pressed and if it is it calls MoveSpriteUp();
        private void MainGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                MoveSpriteUp(); 
                e.Handled = true; //tell the program that space has been handled and not to apply this keypress to any other controls 
            }
            
        }

        //This checks to see if any menu options are showing and if so, it returns
        //otherwise, it sets the spritedirection to up so the character movbes upwards when the gametimer fires
        //If the gametime is disabled, i.e game is paused, this will also start the game by re-enabling the gameTimer and backgroundTimer
        //which starts the background parralax scrolling, and also moves all obstacles off to the right of the screen
        //so they will appear when the gameTimer fires

        private void MoveSpriteUp() {

            //exit if any menu is showing
            if (pnlHighScore.Visible == true) return;
            if (pnlCharacter.Visible == true) return;
            if (pnlSound.Visible == true) return;
            if (pnlMainMenu.Visible == true) return;

            //if space is pressed, set direction to -1 so that mainsprite will rise upwards via the game timer
            spriteDirection = (int)SpriteUpDown.Up;

            //if game hasnt started, then start the game and scroll the background
            if (gameTimer.Enabled == false) 
            {
                gameTimer.Enabled = true;
                backgroundTimer.Enabled = true;

                for (int i = 0; i < 4; i++)
                {
                    RepositionObstacleToRightOfScreen(Obstacles[i]); //start with all obstacles hidden off screen
                }
            }
        }

        //This checks if the mouse buttonis pressed and if it is it calls MoveSpriteUp();
        private void pbBackground_MouseDown(object sender, MouseEventArgs e)
        {
            MoveSpriteUp();
        }

        //This checks if the mouse button is up and if it is it sets the spritedirection so it falls when the gameTimer fires
        private void pbBackground_MouseUp(object sender, MouseEventArgs e)
        {
            spriteDirection = (int)SpriteUpDown.Down; //if space is unpressed, set direction to 1 so that mainsprite will fall to the ground via the game timer            
        }
        
        //checks to see if the palyer has just pressed P or Escape. if so, it calls ShowOptions() which also pasues the game
        //otherwise it checks to see if space key has been de-pressed, and if so, it sets the sprite to fall down
        private void MainGame_KeyUp(object sender, KeyEventArgs e)
          {
            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape) { //on P or escape, pause the game and show options
                ShowOptions(); 
                e.Handled = true;
            }

            else if (e.KeyCode == Keys.Space)
            {
                spriteDirection = (int)SpriteUpDown.Down; //if space is unpressed, set direction to 1 so that mainsprite will fall to the ground via the game timer                
                e.Handled = true; //tell the program that space has been handled and not to apply this keypress to any other controls
            }
            
        }


        //this is fired when the gameTimer ticks.
        //it moves the sprite up or down according to the spriteDirection and gravity. gravity determines how fast the sprite moves.
        //each obstacle is then moved according to the obstacleSpeed variable.
        //if the obstacles has moved off the left side of the screen, the score is updated and the obstacle is repositioned to the far right
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            imgSprite.Top +=  (gravity * spriteDirection); //setting the sprite top property will make it rise or fall, based on the current direction which is a positive 1 , negative 1 or 0 
            
            for (int i = 0; i < 4; i++) //check each obstacle and reposition it or update the score
            {
                if (Obstacles[i].Left >= (0 - Obstacles[i].Width)) //check is this obstacle completely off the screen
                {
                    Obstacles[i].Left -= obstacleSpeed;  // need to do minus to move obstacle from right to left                    
                }

                if ((Obstacles[i].Left + Obstacles[i].Width <= 0)) // check if this obstacle has gone of screen - must check less than or equal to zero, otherwise the sprite wasn not reappaearing
                {
                    UpdateScore(); //increase the score as obstacle has been cleared
                    RepositionObstacleToRightOfScreen(Obstacles[i]); //now reposition to the far right so it is ready to reappear
                }

            }

        }

        //this updates the player count, updates the score on screen and play a sound to let the player know they have scored
        private void UpdateScore()
        {            
            playersScore++; //add 1 to the score
            lblScore.Text = playersScore.ToString(); //update the score on screen
            PlayAudioScore(); //play the score sound
        }

        //this returns true if there has been a clash between the game charachter and the top/bottom of the screen
        //bounds and IntersectsWith  is used below to check if any two objects have clashed / overlapped at all
        private bool ClashOccured() {
            
            if (imgSprite.Bounds.IntersectsWith(pbFloor.Bounds)) return true;

            for (int i = 0; i < 4; i++) //check each obstacle if its collided with the sprite
            {
                if (imgSprite.Bounds.IntersectsWith(Obstacles[i].Bounds)) return true;
            }
            
            if (imgSprite.Top <= 0) {
                return true; //if top is less than zero then player has gone too high and hit the "ceiling"        
            }
            
            return false;
        }

        //this is called when the player crashes
        //it stops the player from moving and plays a crash sound and disables the gametimer and background timer
        //it then moves the character and obstacles off screen and forces the screen to be redrawn without these
        //Finally, it shows the High Score panel and calls ShowAddPlayerName which allows the player to save their name if appropriate
        private void StopGame()
        {
            spriteDirection = (int)SpriteUpDown.Staionary;  //if there is a clash, setting sprite direction to zero will stop it from moving up or down

            PlayAudioCrash(); //play the crash sound

            gameTimer.Enabled = false; //on a clash, pause the main game timer too
            backgroundTimer.Enabled = false;

            imgSprite.Top = formHeight + 500; //move the game charachter off screen so the paint event will no longer show it
            for (int i = 0; i < 4; i++) 
            {
                RepositionObstacleToRightOfScreen(Obstacles[i]); //Clear the screen of all obstacles
            }            
            
            pbBackground.Invalidate(); //redraw background with images hidden - will draw

            //show the high score panel
            pnlHighScore.Visible = true;
            btnStartGame.Visible = true; 
            
            //allow the player to add their name if appropriate
            ShowAddPlayerName();
            
        }


        //this randomly repositions the obstacles to the far right - off the screen
        //both the top and left positions are set randomly
        private void RepositionObstacleToRightOfScreen(PictureBox Obstacle) {
            //set the obstacle to a random left position after the form width
            Obstacle.Left =  rnd.Next(formWidth, formWidth + 3000);   
            
            //set the obstacle to a random height, except for the top and bottom 100 pixels 
            Obstacle.Top = rnd.Next(100, pbBackground.Height - 100);  
        }

        //this checks to see if the player has beat someone elses previous score
        //if they have it enables the controls and buttons to allow the player to enter their name
        private void ShowAddPlayerName()
        {
            bool allowSaveScore = false; //this field will be used to see if the player can save their name
            
            if (playersScore == 0) return;  //return if score is not set to a value above 0

            highscoresList = highscoresList.OrderByDescending(highScore => highScore.Score).Take(5).ToList(); //Takes the top 5 scores after sorting them in order of highest score

            //if there are less than 5 items in highscores in list then allow to save anyway regardless of their score
            //maybe they just started playing the game
            if (highscoresList.Count < 5) allowSaveScore = true; 
            else
            {   
                //otherwise, I need to see if their current score is higher than a score saved in the list
                foreach (HighScores highscore in highscoresList) //I loop throgh each highscore in the list
                {
                    if (playersScore > highscore.Score) //and check if the players score is higher than one in the list
                    {
                        allowSaveScore = true; //if it is, I set the variable to indicate the score needs to be saved
                        break; // and then exit the loop
                    }
                }
            }


            if (allowSaveScore == false) return; //return if their score is not high enough
            
            //otherwise I enable the  controls and button to allow the player to save their name
            //i also hide the startgame button as this will be shown once the name has been saved
            btnAddName.Visible = true;
            tbAddName.Visible = true;
            lblAddName.Visible = true;
            btnStartGame.Visible = false;

        }

        //this plays the crash sound file
        private void PlayAudioCrash()
        {   
            if (gameSettings.SoundOn == false) return; //first, check to see if sound effects are enabled
            audioFileCrash.CurrentTime = new TimeSpan(0L); //play from begining by setting the start time to 0 before playing
            outputDeviceCrash.Play(); //play the sound 
        }

        //this plays the music sound file
        private void PlayAudioMusic() 
        {
            if (gameSettings.MusicOn == false) outputDeviceMusic.Stop(); //if the music is disabled, the music is also stopped
            else
            {
                audioFileMusic.CurrentTime = new TimeSpan(0L);  //play from begining by setting the start time to 0 before playing
                outputDeviceMusic.Play(); //play the music 
            }
        }

        //this plays the score sound file
        private void PlayAudioScore() 
        {
            if (gameSettings.SoundOn == false) return; //first, check to see if sound effects are enabled
            audioFileScore.CurrentTime = new TimeSpan(0L); //play from begining by setting the start time to 0 before playing
            outputDeviceScore.Play();  //play the sound 

        }

        //this calls the ResizeGameWindows everytime the game window is resized
        private void MainGame_Resize(object sender, EventArgs e)  
        {
            ResizeGameWindows();
        }

        //this calls ScollBackground everytime the backgroundTimer ticks.
        //ScollBackground sets the new position for each background image 
        //Once set, pbBackground.Invalidate forces the background image to clear and repaint on screen
        private void backgroundTimer_Tick(object sender, EventArgs e)
        {

            ScollBackground();   //this will set the variables that reposition the background                 
            pbBackground.Invalidate(); //by invalidating the background, pbBackground_Paint is called automatically and the screen is redrawn
        }


        //This called everytime the background timer fires
        //its recacluates the new position of each background image
        //the paint event then draws each image at the new position calculated
        private void ScollBackground()
        {

            //check to see if the background image has completely moved off the screen
            //and if it has move it to the right side of the screen according to the formwidth (backgroundRestartPos)
            //this is done for both images in every layer of the background

            //this -4 adjustment is needed to hide a gap between the two sky images at layer 0
            if (Background0X1 + Background0A.Width <= 0) Background0X1 = backgroundRestartPos - 4; 
            if (Background0X2 + Background0B.Width <= 0) Background0X2 = backgroundRestartPos - 4;

            if (Background1X1 + Background1A.Width <= 0) Background1X1 = backgroundRestartPos;
            if (Background1X2 + Background1B.Width <= 0) Background1X2 = backgroundRestartPos;
            
            if (Background2X1 + Background2A.Width <= 0) Background2X1 = backgroundRestartPos;
            if (Background2X2 + Background2B.Width <= 0) Background2X2 = backgroundRestartPos;
            
            if (Background3X1 + Background3A.Width <= 0) Background3X1 = backgroundRestartPos;
            if (Background3X2 + Background3B.Width <= 0) Background3X2 = backgroundRestartPos;

            //this -12 adjustment is needed to hide a gap between the two sky images at layer 4
            if (Background4X1 + Background3A.Width <= 0) Background4X1 = backgroundRestartPos - 12; 
            if (Background4X2 + Background3B.Width <= 0) Background4X2 = backgroundRestartPos - 12;

            //the following adjusts the X cordinate (left position) of each image by subtracting a larger number for each layer            
            //the same subtraction is applied to each image in the same layer
            //te higher the number, the faster that layer moves - so layer 0 is -4 and the fron most is -12 to move faster
            //the pbBackground_Paint then draws the image on the screen at that position

            Background0X1 -= 4;
            Background0X2 -= 4;

            Background1X1 -= 6;
            Background1X2 -= 6;

            Background2X1 -= 8;
            Background2X2 -= 8;

            Background3X1 -= 10;
            Background3X2 -= 10;

            Background4X1 -= 12;
            Background4X2 -= 12;
        }

        //this is the main event that redraws the screen
        //initially, the sprite and obstacles picrtureboxes were shown on screen, and their positions were updated to make them move
        //however, this casued a flickering effect in the transparent area that did not look good
        //instead, the  picture box for the sprite and obstacles are hidden, but their positions as still updated.
        //The positons of the pictureboxes are then used to draw the obstacles and sprite directly after the layered backgound images
        //As these are drawn directly, there is no flickering and the game plays much better

        private void pbBackground_Paint(object sender, PaintEventArgs e)
        {
            //this redraws each background image at the required X Cordinate - as set in ScollBackground()
            
            e.Graphics.DrawImage(Background0A, Background0X1, 0f); //pass in the calculated image x coordinate and 0 for y coordinate
            e.Graphics.DrawImage(Background0B, Background0X2, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
 
            e.Graphics.DrawImage(Background1A, Background1X1, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
            e.Graphics.DrawImage(Background1B, Background1X2, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
 
            e.Graphics.DrawImage(Background2A, Background2X1, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
            e.Graphics.DrawImage(Background2B, Background2X2, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
 
            e.Graphics.DrawImage(Background3A, Background3X1, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
            e.Graphics.DrawImage(Background3B, Background3X2, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
              
            e.Graphics.DrawImage(Background4A, Background4X1, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 
            e.Graphics.DrawImage(Background4B, Background4X2, 0f); //pass in the calculated image x coordinate and 0 for y coordinate 

            //I had to add 30 to the sprite thats drawn so if it clashes, it looks like it did instead of looking like it clashed too early
            e.Graphics.DrawImage(spriteShow, imgSprite.Left + 30, imgSprite.Top);

            //now draw each obstacle
            for (int i = 0; i < 4; i++) 
            {
                //now for each obstacle, also draw that at the same coordinates as the related picturebox for the obstacle
                e.Graphics.DrawImage(Obstacles[i].Image, Obstacles[i].Left, Obstacles[i].Top, Obstacles[i].Width, Obstacles[i].Height);                
            }

        }

        //this is called from the spriteAnimTimer when ir fires
        //it checks what image is currently showing from the sprite
        //and cycles to the next one, starting from the begining when it reaches the end
        private void spriteAnimTimer_Tick(object sender, EventArgs e)
        {
            spriteCurrent++; //increment the spriteCurrent counter

            //set count back to 0 so we start showing from first image again if the last has been shown
            if (spriteCurrent > 3) spriteCurrent = 0; 

            if (spriteCurrent == 0) {
                spriteShow = sprite0; //set to starting sprite move image
            }
            else if (spriteCurrent == 1)
            {
                spriteShow = sprite1; //set first sprite move image               
            }
            else
            {
                spriteShow = sprite2; //set second sprite move image
            }

        }


        //this is called everytime the clashTimer fires
        //if checks if a clash has occured and if it has, the game is stopped
        private void clashTimer_Tick(object sender, EventArgs e)
        {
            if (ClashOccured()) //check if game sprite has clashed with other objects 
            {                       
                StopGame(); //if so, stop the game
            }
        }

        //this is called after the player clicks the button to add their name to the highscores
        //it checks tha the player has a score greater than 0 and they have entered a value for their name
        //it then adds their name to the highscores list, saves it to a file and updates the on screen scores
        //finally, it reenables the start game button
        private void btnAddName_Click(object sender, EventArgs e)
        {
            if (playersScore == 0) return;  //return if score is not set

            if (tbAddName.Text.Trim().Length == 0) //check if no name eneterd and if not ask the user to input this
            {
                MessageBox.Show("Please enter your name");
                return;
            }

            HighScores highscore = new HighScores(); //add a new high score object
            highscore.Name = tbAddName.Text;         //set the name 
            highscore.Score = playersScore;          //set the score

            highscoresList.Add(highscore);           //add this highscore object to the high score list


            // save the score to the highscore file - this will only save the top 5 scores, so any score less than this players will be removed
            SaveScores();   

            UpdateFormHighScores();  //update the screen to show the new added name

            tbAddName.Visible = false;  //hide the controls to add a new highscore as this has just been done
            btnAddName.Visible = false;
            lblAddName.Visible = false;
            btnStartGame.Visible = true;  //show the start game button

        }

        //This is called when the player starts the game
        //it resets the players score to 0 and shows 0 on screen
        //it hides all objects off screen at a random position
        //it hides the highscore screen and positions the sprite to the center of the screen
        private void btnStartGame_Click(object sender, EventArgs e)
        {   
            playersScore = 0;   //reset the score to 0
            lblScore.Text = "0";  //show this on the screen
            
            for (int i = 0; i < 4; i++) //Clear the screen of all obstacles
            {
                RepositionObstacleToRightOfScreen(Obstacles[i]);
            }

            pnlHighScore.Visible = false;  //hide the highscore screen
            ResetGameCharachterPositionToMiddle(); //move the sprite to the middle of the screen
        }

        //this repositions the sprite picturebox to the middle of the screen.        
        private void ResetGameCharachterPositionToMiddle() {
            imgSprite.Top = (formHeight / 2) - (imgSprite.Height / 2); //position the game character to screen middle - this is where the paint event will darw this
            pbBackground.Invalidate(); //the invalidate forces the backgroudn to redraw with the sprite at thi snew position
        }

        //This switches sound effects on/off images according to the users selection
        //it then saves the setting to the gamesettings file
        private void pbSoundOnOff_Click(object sender, EventArgs e)
        {

            if (gameSettings.SoundOn == true) //if sound is on, need to disable it
            {
                gameSettings.SoundOn = false; //disable the sound
                pbSoundOnOff.Image = Properties.Resources.SoundEffectsOff; //switch the image to sound off
            }
            else //if sound is off, need to enable
            {
                gameSettings.SoundOn = true;  //enable the sound
                pbSoundOnOff.Image = Properties.Resources.SoundEffectsOn; //switch the image to sound on
            }

            SaveGameSettings(); //after setting the sound, save it to the settings file for next time the game loads

        }

        //This switches music on/off images according to the users selection
        //it then saves the setting to the gamesettings file

        private void pbMusicOnOff_Click(object sender, EventArgs e)
        {
            if (gameSettings.MusicOn == true) //if music is on, need to disable it
            {
                gameSettings.MusicOn = false;  //disable the music
                pbMusicOnOff.Image = Properties.Resources.MusicOff; //switch the image to music off
                PlayAudioMusic();
            }
            else
            {
                gameSettings.MusicOn = true; //enable the music
                pbMusicOnOff.Image = Properties.Resources.MusicOn; //switch the image to music on
                PlayAudioMusic(); //if it has just been enabled, set the music to start playing
            }

            SaveGameSettings(); //after setting the sound, save it to the settings file for next time
        }

        //this is called when the user selects an avatar for their sprite, the charachter is switched to their choice
        private void pbSpriteA_Click(object sender, EventArgs e)
        {
            SwapAndSaveGameSprite(1);
        }

        //this is called when the user selects an avatar for their sprite, the charachter is switched to their choice
        private void pbSpriteB_Click(object sender, EventArgs e)
        {
            SwapAndSaveGameSprite(2);
        }

        //this is called when the user selects an avatar for their sprite, the charachter is switched to their choice
        private void pbSpriteC_Click(object sender, EventArgs e)
        {
            SwapAndSaveGameSprite(3);
        }


        //this is called when the user selects their sprite avatar
        //the sprite selection is passed in and saved to the gameSettings
        //The settings file is then updated for the next time the game loads so the correct selection shows
        //The correct sprite images for the animation are loaded according to their selection
        //the charchter panel is then hidden and the main menu panel shows instead
        private void SwapAndSaveGameSprite( int gameSprite) {
            gameSettings.GameSprite = gameSprite; //Set the game sprite according to the users preference
            SaveGameSettings(); //after setting the sprite, save it to the file
            LoadGameSprite(); // Load the correct graphics for the selected sprite
            pnlCharacter.Hide(); // auto close the character screen after the selection
            pnlMainMenu.Show(); // and show the main menu screen
            pnlMainMenu.BringToFront(); //and bring it to the front
        }

        //this checks to see if the music file has finished playing to the end, and if it has, the music restarts from the begining
        private void musicLooper_Tick(object sender, EventArgs e)
        {
            //check to see if the position is equal or greater than the music length
            if (audioFileMusic.Position >= audioFileMusic.Length) 
            {
                //if it is, reset the music to play from begining by setting current time to 0
                audioFileMusic.CurrentTime = new TimeSpan(0L);  
            }
        }


        //this is called when the player presses play from the main menu
        //the mainmenu is hidden, and the game shows instead
        //finally, the game character is reset to the middle of the screen
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pnlMainMenu.Hide(); //hide the main menu
            pnlMainGame.Show(); //show the game screen
            ResetGameCharachterPositionToMiddle(); //also bring the game screen to the front

        }

        //this is called when the user selects sound settings
        //the main menu is hidden and the sound menu shows instead
        private void pbSettings_Click(object sender, EventArgs e)
        {
            pnlMainMenu.Hide(); //hide the main menu
            pnlSound.Show();    //show the sound menu
            pnlSound.BringToFront();  //also bring the sound screen to the front

        }

    }
}
