Public Class Form1

    Dim road(7) As PictureBox
    Dim fimdejogo As Boolean = False
    Dim score As Integer = 0
    Dim speed As Integer

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        speed = 2
        fimdejogo = False
        score = 0
        road(0) = PictureBox1
        road(1) = PictureBox2
        road(2) = PictureBox3
        road(3) = PictureBox4
        road(4) = PictureBox5
        road(5) = PictureBox6
        road(6) = PictureBox7
        road(7) = PictureBox8

    End Sub

    Private Sub RoadMover_Tick(sender As Object, e As EventArgs) Handles RoadMover.Tick

        For i As Integer = 0 To 7 Step 1
            road(i).Top += speed

            If road(i).Top >= Me.Height Then
                road(i).Top = -road(i).Height
            End If

        Next

        If (score > 20 And score < 39) Then speed = 3
        If (score >= 40 And score < 59) Then speed = 4
        If (score >= 60 And score < 69) Then speed = 5
        If (score >= 70) Then speed = 7

        txtSpeed.Text = "Speed: " & speed

        If (CarHitBox.Bounds.IntersectsWith(EnemyCar1.Bounds)) Then gameover()
        If (CarHitBox.Bounds.IntersectsWith(EnemyCar2.Bounds)) Then gameover()
        If (CarHitBox.Bounds.IntersectsWith(EnemyCar3.Bounds)) Then gameover()
        If (CarHitBox.Bounds.IntersectsWith(EnemyCar4.Bounds)) Then gameover()

    End Sub

    Private Sub gameover()

        fimdejogo = True
        End_Text.Visible = True
        btnReplay.Visible = True
        RoadMover.Stop()
        Left_mover.Stop()
        Right_mover.Stop()
        Enemy1_mover.Stop()
        Enemy2_mover.Stop()
        Enemy3_mover.Stop()
        Enemy4_mover.Stop()

        Explosion.Left = Car.Left - 20
        Explosion.Visible = True

    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.Right And fimdejogo = False Then
            Right_mover.Start()
        End If

        If e.KeyCode = Keys.Left And fimdejogo = False Then
            Left_mover.Start()
        End If

    End Sub

    Private Sub Left_mover_Tick(sender As Object, e As EventArgs) Handles Left_mover.Tick

        If (Car.Location.X > 0) Then
            Car.Left -= 3
            CarHitBox.Left -= 3
        End If

    End Sub

    Private Sub Right_mover_Tick(sender As Object, e As EventArgs) Handles Right_mover.Tick

        If (Car.Location.X < 195) Then
            Car.Left += 3
            CarHitBox.Left += 3
        End If

    End Sub

    Private Sub Form1_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp

        Right_mover.Stop()
        Left_mover.Stop()

    End Sub

    Private Sub Enemy1_mover_Tick(sender As Object, e As EventArgs) Handles Enemy1_mover.Tick

        EnemyCar1.Top += speed

        If EnemyCar1.Top >= Me.Height Then
            score += 1
            txtScore.Text = "Score: " & score
            EnemyCar1.Top = -(CInt(Math.Ceiling(Rnd() * 200)) + EnemyCar1.Height)
            EnemyCar1.Left = CInt(Math.Ceiling(Rnd() * 48)) + 0
        End If

    End Sub

    Private Sub Enemy2_mover_Tick(sender As Object, e As EventArgs) Handles Enemy2_mover.Tick

        EnemyCar2.Top += speed * 1.75

        If EnemyCar2.Top >= Me.Height Then
            score += 1
            txtScore.Text = "Score: " & score
            EnemyCar2.Top = -(CInt(Math.Ceiling(Rnd() * 200)) + EnemyCar2.Height)
            EnemyCar2.Left = CInt(Math.Ceiling(Rnd() * 48)) + 48
        End If

    End Sub

    Private Sub Enemy3_mover_Tick(sender As Object, e As EventArgs) Handles Enemy3_mover.Tick

        EnemyCar3.Top += speed * 1.2

        If EnemyCar3.Top >= Me.Height Then
            score += 1
            txtScore.Text = "Score: " & score
            EnemyCar3.Top = -(CInt(Math.Ceiling(Rnd() * 200)) + EnemyCar3.Height)
            EnemyCar3.Left = CInt(Math.Ceiling(Rnd() * 48)) + 96
        End If

    End Sub

    Private Sub Enemy4_mover_Tick(sender As Object, e As EventArgs) Handles Enemy4_mover.Tick

        EnemyCar4.Top += speed * 1.6

        If EnemyCar4.Top >= Me.Height Then
            score += 1
            txtScore.Text = "Score: " & score
            EnemyCar4.Top = -(CInt(Math.Ceiling(Rnd() * 200)) + EnemyCar4.Height)
            EnemyCar4.Left = CInt(Math.Ceiling(Rnd() * 48)) + 144
        End If

    End Sub

    Private Sub btnReplay_Click(sender As Object, e As EventArgs) Handles btnReplay.Click

        Me.Controls.Clear()
        InitializeComponent()
        Form1_Load(e, e)

    End Sub
End Class
