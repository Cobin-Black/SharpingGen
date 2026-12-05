using System;
using System.Windows.Forms;

public class InputExampleForm : Form
{
    public InputExampleForm()
    {
        // Capture key events before they are passed to the focused control
        this.KeyPreview = true;
        this.KeyDown += Form_KeyDown;
    }

    private void Form_KeyDown(object sender, KeyEventArgs e)
    {
        // Process key input within the application boundary
        Console.WriteLine($"Key pressed: {e.KeyCode}");
    }
}