# Midnight

## Table of Contents

- [About the Game](#about-the-game)
- [Launching The Game](#getting-started)
- [Development Challenges](#development-challenges)
- [Features to Highlight](#features-to-highlight)
- [Future Development Plans](#future-development-plans)
- [Reflection](#reflection)

## About the Game

*Midnight* is a 2D narrative-driven adventure game about emotional resilience. The main character is a young girl who falls into a lucid dream set inside one of her late father's paintings. In this dream world, she gets to interact with her father who is in the form of a talking stone statue, and he tells her that she will go on a journey to overcome her emotional struggles in this painted world.

The game combines platforming, side-scrolling flying mechanics, and narrative dialogue. The player travels through a fantasy world on the back of a giant swan, overcoming different weather obstacles, including rain, lightning, and wind. Each type of weather represents a different emotion that the protagonist must confront - sadness, anger, and despair.

*Midnight* has the purpose of conveying a message about moving forward despite life’s challenges. The game's artistic and musical style is inspired by *GRIS*, *Child of Light*, *Coraline*, and *Barbie in the 12 Dancing Princesses*.

## Getting Started

### Running the Game

Builds for Mac and Windows, as well as the gameplay video can be viewed and downloaded here: https://drive.google.com/drive/folders/1_sI1jj5ReRzrbGk8tn54kx3-OH41NMq0?usp=sharing 
(For both builds, you just unzip the compressed file. For the Windows build specifically, you'll have to also go into the folder and click on the .exe file)

Additional documentation: https://drive.google.com/drive/folders/1LOKD5Azv7VfOqcOVq5t3pwKu8qy1Ee4h?usp=sharing 

## Development Challenges

### Understanding Coroutines and Scene Transitions

One of the bigger learning experiences for me throughout this project was understanding how coroutines work.

One particular example was the vignette effect I implemented for scene transitions. I wanted the vignette to gradually close before loading the next scene. However, I ran into an issue where the intensity values were updating correctly in the console, but the visual effect was not appearing in the game.

Through working on this, I gained a better understanding of `yield return null`, which allows a coroutine to suspend its execution until the next frame.

```csharp
public IEnumerator VignetteClose(Action callback)
{
    vignette.intensity.overrideState = true;
    vignette.active = true;
    elapsedTime = 0f;
    vignette.intensity.value = 0f;

    while (elapsedTime < duration)
    {
        elapsedTime += Time.unscaledDeltaTime;

        vignette.intensity.value = Mathf.Lerp(
            0f, 1f, Mathf.Clamp01(elapsedTime / duration)
        );

        yield return null;
    }

    vignette.intensity.value = 1f;

    callback?.Invoke();
}
```

```csharp
public void StartInterlude()
{
    fadeInFadeOut.StartCoroutine(
        fadeInFadeOut.VignetteClose(
            () => SceneManager.LoadScene(Config.config.interludeScene)
        )
    );
}
```

As I progressed through the project, I became much more comfortable using coroutines and developed a better intuition for when to use them instead of putting logic inside `Update()`. I ended up using them throughout the game for weather spawning, dialogue timing, level progression, scene transitions, and the player's death sequence.

### Automatically Resizing Dialogue Boxes

Another thing I struggled with was manually adjusting the width and height of the dialogue boxes for every single line of dialogue. This was quite time-consuming, especially considering the amount of dialogue in the game.

I experimented with Unity's Content Size Fitter component, but also ran into issues with the text wrapping incorrectly.

I eventually implemented a system that dynamically adjusts the size of the dialogue box based on the dimensions of the text. I used `LayoutRebuilder.ForceRebuildLayoutImmediate()` to ensure that the text layout was updated before retrieving its dimensions. However, I am still noticing problems with it, such as some text still being a bit longer than its dialogue box, so I have yet to come up with a better way to accomplish what i would like to through research and gaining more understanding on this. 

### Structuring Levels and Mini-Levels

One of the bigger challenges I faced was figuring out how to structure my levels. Each level consists of multiple mini levels that differ in duration, weather intensity, obstacle speed, and the frequency at which weather obstacles spawn. Initially, my configuration file contained a lot of individual variables, which became difficult to manage as the game grew.

To solve this, I created two custom data classes, `LevelConfig` and `MiniLevelConfig`, which allowed me to organize the configurations of each level and its corresponding mini levels.

### Pause Menu and Vignette Transition Bug

Throughout this project, I also learned more about Unity's post-processing system, how to modify Volume components through code.

An issue I ran into was when trying to transition from the pause menu back to the main menu using the vignette effect. When the game was paused, `Time.timeScale` was set to 0, which meant that `Time.deltaTime` also became 0. Since I was using `Time.deltaTime` to gradually increase the intensity of the vignette, the coroutine was still running, but the intensity was no longer changing. As a result, the transition would never finish and the next scene would never load. I solved this by using `Time.unscaledDeltaTime` instead, which is independent of the game's time scale.

```csharp
elapsedTime += Time.unscaledDeltaTime;

vignette.intensity.value = Mathf.Lerp(
    0f, 1f, Mathf.Clamp01(elapsedTime / duration)
);
```

This helped me understand how Unity handles time when a game is paused, as well as when it is more appropriate to use `Time.unscaledDeltaTime` instead of `Time.deltaTime`, particularly when working with UI animations and scene transitions.

## Features to Highlight

### Dynamic Weather System

One of the features I am most happy with is the weather system. Since each level has a different weather obstacle, I wanted to create a system that could handle all three weather types without having to write completely separate logic for each one.

I made use of inheritance and polymorphism to accomplish this. For example, `LightningMovementBehavior` inherits from `WeatherMovementBehavior` but overrides the `MakeWeatherMove()` method, since lightning behaves differently from rain and wind.

```csharp
public override void MakeWeatherMove(
    float weatherActionLeftSpeed,
    float weatherActionFallSpeed)
{
    StartCoroutine(MakeLightningStrike());
}
```

I also wanted to give the player some time to react before being struck by lightning. To accomplish this, the lightning initially appears at a lower opacity with its collider disabled. After a certain amount of time, the opacity increases and the collider is enabled.

```csharp
public IEnumerator MakeLightningStrike()
{
    yield return new WaitForSeconds(
        Config.config.timeBetweenLightningStrikes
    );

    Color tempColor = spriteRenderer.color;
    tempColor.a = 1f;
    spriteRenderer.color = tempColor;

    collider_2D.enabled = true;

    yield return new WaitForSeconds(
        Config.config.timeToDestroyLightningStrike
    );

    Destroy(gameObject);
}
```

The weather system also randomizes the order in which spawners are activated, making the gameplay less predictable.

### Dialogue System and MVC Architecture

I wanted to practice using MVC architecture in this project and thought the dialogue system would be a good opportunity to do so. I separated the dialogue system into three scripts:

- `DialogueModel.cs` – Stores the dialogue text, characters, dialogue groups, and timing information.
- `DialogueUI.cs` – Handles the visual representation of the dialogue.
- `DialogueController.cs` – Handles when the dialogue starts, progresses, and ends.

I also created custom serializable data classes so that I could write and organize the dialogue directly in the Unity Inspector instead of hardcoding it.

```csharp
public enum Character
{
    FATHER,
    DAUGHTER
}

[Serializable]
public class ItemData
{
    public Character character;
    public string text;

    public float imageWidth;
    public float imageHeight;

    public float seconds;
}

[Serializable]
public class DialogueGroup
{
    public List<ItemData> dialogues = new List<ItemData>();
}
```

This made it much easier to make changes to the dialogue throughout the development of the game.

### Player Death Sequence

Rather than immediately restarting the level when the player runs out of health, I wanted to make the death sequence a little more interesting visually. When the player's health reaches zero, the player loses control of the swan, the swan gradually rotates, and it falls off the screen.

I accomplished this using coroutines, Unity's physics system, and an `Action` as a callback.

```csharp
public IEnumerator PlayerFall(Action onFallComplete)
{
    player.GetComponent<Rigidbody2D>().gravityScale = 11f;

    while (player.transform.position.y > -10f)
    {
        yield return null;
    }

    player.GetComponent<Rigidbody2D>().gravityScale = 0;

    onFallComplete?.Invoke();
}
```

Once the player has fallen off the screen, the callback is invoked, which triggers the vignette transition and reloads the gameplay scene. I particularly enjoyed figuring out how to make several different systems communicate with each other to create one continuous sequence.

### Switching Input Action Maps

Since the game switches between flying gameplay and walking interludes, I made use of Unity's new Input System to create different action maps for different gameplay states.

I also created an empty action map that I could switch to whenever I needed to temporarily disable player movement, such as during dialogue or the player death sequence.

```csharp
public void DisableInputActions()
{
    playerInput.SwitchCurrentActionMap(emptyAction);
}

public void EnableGirlInterludeMovements()
{
    playerInput.SwitchCurrentActionMap(
        girlInterludeMovementsActions
    );
}

public void EnableGirlFlying()
{
    playerInput.SwitchCurrentActionMap(girlFlyingActions);
}
```

This allowed me to manage player input from one script rather than having to individually enable and disable different movement functionalities.

### Scrolling Backgrounds

To create the illusion that the swan is continuously flying through the world, I implemented a scrolling background system. Instead of constantly moving, destroying, and recreating background objects, I manipulated the UV coordinates of the background textures.

```csharp
void Update()
{
    for (int i = 0; i < rawBgImages.Count; i++)
    {
        rawBgImages[i].uvRect = new Rect(
            rawBgImages[i].uvRect.position +
            new Vector2(Config.config.scrollSpeed, 0) *
            Time.deltaTime,
            rawBgImages[i].uvRect.size
        );
    }
}
```

This was interesting to me because I had not worked much with UV coordinates before. It was a relatively simple way to create the feeling of continuous movement during the flying gameplay

### FMOD Integration

I integrated FMOD into my project to have more control over the audio. I created separate VCAs for the master volume, music, and sound effects, allowing the player to adjust each of them independently through the settings menu.

```csharp
masterVCA = RuntimeManager.GetVCA(masterVCAPath);
musicVCA = RuntimeManager.GetVCA(musicVCAPath);
sfxVCA = RuntimeManager.GetVCA(sfxVCAPath);
```

The values of the sliders in Unity are then used to control the corresponding VCAs in FMOD.

```csharp
public void SetMusicVolume()
{
    musicVCA.setVolume(musicSlider.value);
}
```

This also allowed me to keep the audio management separate from the rest of the gameplay logic.

## Future Development Plans

There are still quite a few things from my original game design document that I did not get to implement within the timeframe of this semester. I would like to continue working on the game over winter break and throughout the next semester.

Some of the features I would like to work on include:

- **Allowing to start from any level in the Unity Editor:** This would make it easier for me to test each part of the game separately.
- **Improving dialogue UI:** I'm been having a problem with the text sometimes overflowing its boxes, and a priority would be to figure out a different way to solve this issue.
- **More QA testing:** Perhaps I could get some friends to play the game to see if they will run into any bugs that I don't run into as I know how to play the game. 
- **Collectibles and achievements:** Implementing a collectible system where the player can collect items that represent gifts the girl received from her father in real life. I would also like to create a separate UI where the player can view all the items they have collected throughout the game.
- **Additional flying obstacles:** Perhaps implementing towers with openings that the player has to fly through, adding more variety to the flying gameplay beyond the weather obstacles.
- **Additional mini level:** Creating the bonus mini level that was mentioned in the original game design document, where the player has the opportunity to obtain additional collectibles.
- **Platforming mechanics:** Expanding the walking interludes to include jumping and more opportunities to explore and interact with the environment.
- **Ending sequence:** Further developing the final scene where the girl says goodbye to her father and walks through the picture frame that leads back to her bedroom.
- **Art and animations:** I have created a number of the art assets myself, but due to time constraints, there are still some AI-generated assets in the game. I definitely want to replace all of these with my own hand-drawn assets. I would also like to add more character and environmental animations.
- **Gameplay balancing:** Spending more time playtesting and adjusting the duration, difficulty, and pacing of each level to make the gameplay more engaging.
- **Save system:** Expanding the existing save system to also keep track of collectibles and achievements.

My first priorities would be fixing the dialogue UI, then finishing the art and implementing the collectible system, followed by expanding the gameplay and polishing the overall experience.

My ultimate goal is to get *Midnight* to a point where I feel comfortable releasing it on Steam. Ideally, I would like to accomplish this before I graduate at the end of next semester, in Spring 2027. I want the game to feel like a polished product rather than just a semester project. I would also love for *Midnight* to become a part of my game development portfolio, as it brings together several of my interests and skills, including programming, game design, visual art, and music composition.

## Reflection

Throughout the development of *Midnight*, I learned a lot about software engineering, object-oriented programming, software architecture, game design, and Unity. Working independently on this project gave me the opportunity to experiment with different approaches and develop a better instinct for making architectural decisions.

### Coroutines

One of the things I became significantly more comfortable with throughout this project was using coroutines. I learned how their execution can be suspended and resumed across multiple frames without blocking the main thread.

I also learned how to coordinate multiple coroutines. For example, in `MiniLevelManager`, I used `yield return StartCoroutine()` to ensure that the weather deactivation process finished before beginning the break between mini-levels. I also became more comfortable with starting and stopping coroutines and understanding when it makes more sense to use a coroutine rather than `Update()`.

### Singletons and Namespaces

I developed a better understanding of when it is appropriate to use Singletons. In my project, I used a Singleton to give different classes access to configuration variables, such as movement speeds, weather parameters, and scene names. I also learned how `DontDestroyOnLoad()` can be used to preserve an object across scene transitions.

At the same time, I became more aware of why using too many Singletons can be problematic in terms of dependencies between classes.

I also practiced using namespaces to organize related classes. I have a better understanding of the purpose of namespaces and when it would be beneficial to use them now.

### Actions and Events in C#

I spent some time learning about Actions, delegates, and Events in C# and experimenting with how they could be used in my project.

One example where I found Actions particularly useful was in my `VignetteClose()` coroutine. By passing an `Action` as a parameter, I could specify what should happen after the transition finished. This allowed me to reuse the same coroutine for different scene transitions.

I also experimented with Events and the publisher-subscriber pattern. While I did not end up incorporating Events extensively into my project, I am glad I experimented with them, as I have a better understanding of how they can help different systems interact without being directly dependent on one another now.

### GameObject Hierarchy and Rendering Order

I also learned quite a bit about how Unity's GameObject hierarchy works, particularly in relation to UI elements. For example, I learned that UI elements placed lower in the hierarchy within the same Canvas render on top of those placed above them. This was something I had to figure out while working on my dialogue boxes, as I ran into an issue where the background image was covering the text.

I also became more aware of how parenting objects can make managing them easier. For example, I instantiated weather objects as children of their respective spawners, which made it easier to access and remove them at the end of a mini-level.

Additionally, I became more comfortable working with `RectTransform`, automatic UI sizing, and layout components.

### Abstract Classes, Inheritance, and Polymorphism

Throughout this project, I practiced using abstract classes and developed a better instinct for identifying situations where inheritance would be beneficial.

For example, I created `MenuButtonAbstractUI` to contain functionality shared between the main menu and pause menu buttons, while allowing each subclass to have its own specific behavior.

Another example was my weather system, where `LightningMovementBehavior` inherits from `WeatherMovementBehavior` but overrides its movement method. This allowed the weather spawner to interact with different weather types through the same base class.

While I was already familiar with these object-oriented programming concepts, I feel that applying them to a larger project of my own helped me understand their practical benefits better.

### Game Design and Gameplay Progression

I learned more about game design, particularly in terms of difficulty progression, gameplay pacing, and displaying information to the player.

One thing I spent quite a bit of time figuring out was how to separate the main levels into mini-levels in a way that would be clear to the player. I ended up introducing short breaks between mini-levels, gradually activating and deactivating weather hazards, restoring player health, and displaying level progression through the UI.

I also created `LevelConfig` and `MiniLevelConfig` classes, which made it much easier to experiment with different level durations and weather spawning speeds without changing the gameplay logic itself.

This made me realize that just because something works from a programming perspective does not necessarily mean that it makes sense from a player's perspective.

### Save Systems in Unity

Before this project, I had never implemented a save system in Unity. I learned how to use `PlayerPrefs` to store information about the player's current level, mini-level, and interludes.

I also figured out how to reset the player's saved progression when starting a new game while preserving it when continuing an existing game.

This helped me better understand the difference between runtime and persistent data. I also became more aware of the limitations of `PlayerPrefs` and how I could potentially use other approaches, such as JSON serialization, if I wanted to implement a more complex save system in the future.

### Single Responsibility Principle

One of the things I consciously tried to practice throughout this project was the Single Responsibility Principle. I made an effort to separate different types of logic into their own classes rather than having individual classes handle too many aspects at once.

For example, I separated my weather system into `WeatherSystemManager`, `WeatherSpawnerBehavior`, and `WeatherMovementBehavior`, each of which handles a different aspect of the system. I took a similar approach with level progression, health management, scene transitions, input management, and UI functionality.

As the project grew, I really started to see the benefits of this approach. It became much easier to navigate my code, identify where bugs were coming from, and make changes without affecting unrelated functionality. I also developed a better practical understanding of separation of concerns and coupling.

### Model-View-Controller Architecture

I wanted to practice using MVC architecture in this project and thought that my dialogue system would be a good opportunity to do so. I separated the dialogue system into three main classes: `DialogueModel`, which stores the dialogue data, `DialogueUI`, which handles its visuals, and `DialogueController`, which controls the logic of the system.

I appreciated how this separation allowed me to experiment with the appearance of the dialogue boxes without having to modify the dialogue data or its logic.

I think implementing this architecture myself helped me better understand its purpose and why it can be beneficial, rather than simply understanding it in theory.

### Post-Processing

I became more familiar with Unity's post-processing system. I used the Vignette effect to create gradual transitions between scenes by modifying its intensity through `Mathf.Lerp()`.

I ran into a few issues while implementing this feature, which led me to learn more about Volume profiles, override states, and camera post-processing settings.

One particularly useful thing I learned was the difference between `Time.deltaTime` and `Time.unscaledDeltaTime`. I encountered a bug where the vignette transition would not progress when trying to return to the main menu from the pause menu. Figuring out why this was happening helped me understand how Unity handles time.

### Unity's New Input System

Before this project, I had primarily used Unity's older Input Manager, so this was a good opportunity for me to become more comfortable with the new Input System.

I learned how to use `InputActionReference`, retrieve input values through `ReadValue<float>()`, and enable and disable input actions. I also learned how useful action maps can be when a game has multiple gameplay modes.

I created separate action maps for flying gameplay, walking interludes, and situations where player input needed to be disabled entirely. This made managing player controls much easier.

I also strengthened my understanding of the difference between retrieving input in `Update()` and applying physics-related movement in `FixedUpdate()`.

### Unity's Built-in Functions

Throughout the development of the game, I discovered and became more comfortable with several built-in Unity functions that I had either not used before or had not used extensively.

Some examples include:

- `Mathf.Sqrt()` - Experimenting with mathematical transformations of audio volume values.
- `Mathf.Lerp()` - Gradually transitioning between values.
- `Mathf.Clamp01()` - Restricting values to a range between zero and one.
- `Camera.ScreenToWorldPoint()` - Calculating gameplay boundaries based on the camera.

This made me realize how much useful functionality Unity already provides and that it is often worth looking into its existing API before attempting to implement something from scratch.

### The `out` Parameter Modifier in C#

Another smaller but interesting thing I learned was how the `out` keyword works in C#. I encountered it when retrieving the Vignette effect through `TryGet<Vignette>(out var vignetteTemp)` and when retrieving audio volume values through FMOD's API.

I learned how a method can return a value while also assigning data to a variable passed into it.

### Differences Between 2D and 3D Game Development

Since most of my previous game development experience was in 3D, I was interested in seeing how different developing a 2D game would be.

I became more familiar with Unity's 2D physics system, including `Rigidbody2D`, `Collider2D`, and `OnTriggerEnter2D()`. I also gained experience working with sorting layers, scrolling backgrounds, and two-dimensional movement.

At the same time, I found it interesting how many aspects of development remained the same.

### Overall Reflection

One of the things I appreciate most about working on *Midnight* is that I was able to put a lot of the software engineering concepts I had previously learned into practice in a project of my own. I think there is a big difference between understanding a programming concept in theory and developing an instinct for when to use it.

Throughout the project, I frequently went back to restructure and refactor code that was already functional because I realized there were better ways of organizing it. I became much more conscious of how the decisions I make early in development can affect how easily I can extend the project later on.

While I did not get to implement everything I originally planned, I am happy with how much I learned throughout the process.

Overall, I feel that this project helped me improve both as a game developer and as a software engineer. I am looking forward to continuing its development and applying what I have learned to both *Midnight* and my future projects.
