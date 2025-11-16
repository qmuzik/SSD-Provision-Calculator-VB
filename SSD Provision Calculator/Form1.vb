Public Class Form1
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close() 'Closes the program
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        'Varible Declarations
        Dim decDriveSize As Decimal = 0.0 'How big the drive is, in gigabytes
        Dim intProvision As Integer 'Size of Provision calculated 
        Dim intSizeMB As Integer 'Size of drive with provision subtracted from original size 
        Dim decTen_Percent As Decimal = 0.1 '10 percent size provision 
        Dim decFifteen_Percent As Decimal = 0.15 '15 percent size provision 
        Dim decTwenty_Percent As Decimal = 0.2 '20 percent size provision


        'Input for drive size text box
        Try
            decDriveSize = (txtDriveSize.Text)
        Catch ex As Exception
            MessageBox.Show("You must enter numbers into the text box.") 'Prevent someone from entering letters in the text box
            txtDriveSize.Clear()
            radTenPercent.Checked = True
            radFifteenPercent.Checked = False
            radTwentyPercent.Checked = False
        End Try

        'Calculate drive size percentage 
        If radTenPercent.Checked Then
            intProvision = (decDriveSize * decTen_Percent) * 1024
        ElseIf radFifteenPercent.Checked Then
            intProvision = (decDriveSize * decFifteen_Percent) * 1024
        Else
            intProvision = (decDriveSize * decTwenty_Percent) * 1024
        End If

        'Subtract Provision Size from Drive Size 
        intSizeMB = (decDriveSize * 1024) - intProvision


        'Display information 
        lblSizeMB.Text = intSizeMB.ToString()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        'Reset the Radio Buttons
        radTenPercent.Checked = False
        radFifteenPercent.Checked = False
        radTwentyPercent.Checked = False

        'Clear the drive input size
        txtDriveSize.Clear()

        'Clear the Size Label 
        lblSizeMB.Text = String.Empty

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        radTenPercent.Checked = True
    End Sub
    'SSD Provision calculator created by Quincy Muzik 
End Class
