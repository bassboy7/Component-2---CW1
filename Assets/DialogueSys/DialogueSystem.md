# Dialogue System

This package contains the script for a super basic to setup yet highly customisable disalogue system. This is usable in both 2D and 3D projects as it depends on the canvas system!

Now I will explain the most basic way to setup the dialogue system, which you can then customise with your own fonts and assets!
- Right click on your inspector
- Go down to UI (UI Canvas if youre on a 3D project)
- Add a Panel (Rename to DialogueBox or whatever is best for your organisation)
- Set the Canvas Scaler to Scale with screen size and the reference resolution to what suits your project (for example 1920 x 1080)
- Set the opactiy on the colour wheel to 100%
- Change the dimentions of the Panel to what best suits your project (I Usually go for L: 100 T: 500 R:100 B:100)
- Right click your dialogue box and go back down to UI, add ==Text - TextMeshPro==
- If prompted press import **TMP Essentials**
- Customise your text to your preference and what fits your Dialogue Box. For the dimensions I provided above, the sizes I go for are as follows: Font size 70 Bold text W:1500 H:300

## Dialogue Script

Now we can move on to the script itself, which you can now attach to your DialogueBox object in the inspector.

### How does it work?

As you can see the script now asks for a Text component, which you can drag your previously created TMP object into, which should be a child of your DialogueBox.
Below that in the array, you can see the option to add more lines, this will be how you add your dialogue! Simply add as many lines as you would like and the script will do the heavy lifting.

After adding your text, you may be wondering, now what??

Well here im going to explain how the code itself actaully works and how you can go on further customising the dialogue system to your preference

### How do I progress the dialogue?

I have built into the code 2 ways to cycle through the text, one for both Mouse and Controller inputs:

```
 void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) 
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
        }
```
This checks if the left mouse button was pressed this frame, which progresses the dialogue to the next line. This input can be changed to any input. Example: Keyboard.current.spaceKey.wasPressedThisFrame for the spacebar.
```

        if (Gamepad.current.buttonSouth.wasPressedThisFrame) 
        }
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
        }
    }
```
Controller input for the A button on an Xbox controller or the Cross button on a PlayStation controller. Same method of button cusomisation goes for this as well.

### QOL Features

The Dialogue should progress letter by letter to give it a typing effect, this is done through these lines

```
    IEnumerator TypeLine() 
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }
```
What this does is it types each letter one by one with a delay between each letter based on the textSpeed variable which is customised throught the inspector under the lines of text you have written.


### Further Customisation

Since this relies on the Canvas, its super simple to import your own assets and tweak sizes to what suits your own project! So if you dont wanna use the boring old Unity Canvas Assets, you can import your own and change the source image on the fialogue box
Same goes for the font and text customisation.

### Can I choose when the text box appears?

A common question for this code could be making it appear through a trigger rather than on Start. 
This could be done using an OnTriggerEnter variable added to the code and starting it as an inactive gameobject.

### This should wrap up the basics to get started with this code!
Again this is a super barebones script which you can use to its fullest and suit it perfectly to your own projects by simply dragging and dropping the package into it! Enjoy!!