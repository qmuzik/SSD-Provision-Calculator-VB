<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtDriveSize = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.lblSizeMB = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.radTenPercent = New System.Windows.Forms.RadioButton()
        Me.radTwentyPercent = New System.Windows.Forms.RadioButton()
        Me.radFifteenPercent = New System.Windows.Forms.RadioButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(24, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(254, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "SSD Provision Size Calculator "
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(202, 214)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(83, 36)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(94, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Size of Drive (GB):"
        '
        'txtDriveSize
        '
        Me.txtDriveSize.Location = New System.Drawing.Point(141, 62)
        Me.txtDriveSize.Name = "txtDriveSize"
        Me.txtDriveSize.Size = New System.Drawing.Size(100, 20)
        Me.txtDriveSize.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(50, 164)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(99, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Provision size (MB):"
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(12, 214)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(83, 36)
        Me.btnCalculate.TabIndex = 9
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'lblSizeMB
        '
        Me.lblSizeMB.AutoSize = True
        Me.lblSizeMB.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblSizeMB.Location = New System.Drawing.Point(155, 160)
        Me.lblSizeMB.MinimumSize = New System.Drawing.Size(80, 20)
        Me.lblSizeMB.Name = "lblSizeMB"
        Me.lblSizeMB.Size = New System.Drawing.Size(80, 20)
        Me.lblSizeMB.TabIndex = 10
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(107, 214)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(83, 36)
        Me.btnClear.TabIndex = 11
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'radTenPercent
        '
        Me.radTenPercent.AutoSize = True
        Me.radTenPercent.Location = New System.Drawing.Point(28, 114)
        Me.radTenPercent.Name = "radTenPercent"
        Me.radTenPercent.Size = New System.Drawing.Size(45, 17)
        Me.radTenPercent.TabIndex = 12
        Me.radTenPercent.TabStop = True
        Me.radTenPercent.Text = "10%"
        Me.radTenPercent.UseVisualStyleBackColor = True
        '
        'radTwentyPercent
        '
        Me.radTwentyPercent.AutoSize = True
        Me.radTwentyPercent.Location = New System.Drawing.Point(220, 114)
        Me.radTwentyPercent.Name = "radTwentyPercent"
        Me.radTwentyPercent.Size = New System.Drawing.Size(45, 17)
        Me.radTwentyPercent.TabIndex = 13
        Me.radTwentyPercent.TabStop = True
        Me.radTwentyPercent.Text = "20%"
        Me.radTwentyPercent.UseVisualStyleBackColor = True
        '
        'radFifteenPercent
        '
        Me.radFifteenPercent.AutoSize = True
        Me.radFifteenPercent.Location = New System.Drawing.Point(124, 114)
        Me.radFifteenPercent.Name = "radFifteenPercent"
        Me.radFifteenPercent.Size = New System.Drawing.Size(45, 17)
        Me.radFifteenPercent.TabIndex = 14
        Me.radFifteenPercent.TabStop = True
        Me.radFifteenPercent.Text = "15%"
        Me.radFifteenPercent.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(66, 258)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(167, 12)
        Me.Label4.TabIndex = 15
        Me.Label4.Text = "Made by Quincy Muzik Copyright 2020."
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(297, 275)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.radFifteenPercent)
        Me.Controls.Add(Me.radTwentyPercent)
        Me.Controls.Add(Me.radTenPercent)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.lblSizeMB)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtDriveSize)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SSD Provision Size Calculator"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDriveSize As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblSizeMB As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents radTenPercent As RadioButton
    Friend WithEvents radTwentyPercent As RadioButton
    Friend WithEvents radFifteenPercent As RadioButton
    Friend WithEvents Label4 As Label
End Class
