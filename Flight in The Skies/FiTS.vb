Imports System.Runtime.InteropServices
Imports System.Diagnostics
Public Class FiTS
    <Serializable()>
    Class giocatore
        Implements IComparable(Of giocatore)
        Public nome As String
        Public punti As Integer
        Sub New(ByVal _nome As String, ByVal _punti As Integer)
            nome = _nome
            punti = _punti
        End Sub
        Public Function CompareTo(ByVal other As giocatore) As Integer Implements System.IComparable(Of giocatore).CompareTo
            If punti = other.punti Then
                Return 0
            Else
                If punti < other.punti Then
                    Return 1
                Else
                    Return -1
                End If
            End If
        End Function
    End Class
    WithEvents AnimateCloud, DestroyMenu, planeblink, addmissile As New Timer
    Dim screen, lscreen, destroymenuvalue, onmenudestroyed, lives, score, lastval, incrementN, snd As Integer
    Dim blink, lastisvisible, lastdestroy, movecloud, gunasnd, addlife As Boolean
    Dim lastpos, lifepos As Point
    Dim playbtnsize, infobtnsize As SizeF
    Dim missiles, fires As New List(Of Point)
    Dim rand As New Random
    Dim FFF_tusj As System.Drawing.Text.PrivateFontCollection
    Dim nome As String
    Dim scores As New List(Of giocatore)
    Sub FiTS_Load() Handles MyBase.Load
        If My.Computer.FileSystem.FileExists(My.Computer.FileSystem.CurrentDirectory & "\scores.dat") = True Then 'se il file dei punteggi esiste
            Dim deserializ As System.Runtime.Serialization.IFormatter = New System.Runtime.Serialization.Formatters.Binary.BinaryFormatter()
            Dim file As System.IO.Stream = Nothing
            file = New System.IO.FileStream(My.Computer.FileSystem.CurrentDirectory & "\scores.dat", System.IO.FileMode.Open)
            Try
                scores = deserializ.Deserialize(file) 'prova a fare una deserializzazione
            Catch
                scores.Clear()
            End Try
            file.Close()
        End If
        FFF_tusj = New System.Drawing.Text.PrivateFontCollection
        Dim fontMemPointer As IntPtr = Marshal.AllocCoTaskMem(My.Resources.font.Length) 'alloca in memoria uno spazio pari alle dimensioni del font
        Marshal.Copy(My.Resources.font, 0, fontMemPointer, My.Resources.font.Length) 'copia il font nello spazio di memoria allocato
        FFF_tusj.AddMemoryFont(fontMemPointer, My.Resources.font.Length) 'inserisce il font tramite la memoria
        Marshal.FreeCoTaskMem(fontMemPointer)
        gamebox.Image = New Bitmap(gamebox.Width, gamebox.Height)
        AnimateCloud.Interval = 10 'setta a 10 millisecondi la velocità del timer che fà muovere le nuvole
        DestroyMenu.Interval = 1 'setta a 25 millisecondi la velocità del timer che fà scomparire il menu
        planeblink.Interval = 3000
        destroymenuvalue = 450 'imposta il valore di destroymenuvalue
        lastisvisible = True
        CreateMenu() 'crea la schermata iniziale
    End Sub
    Sub FiTS_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If screen = 1 Then 'se ci si trova nel menu
            If Not onmenudestroyed = -1 Then 'se la variabile di ritorno non è "-1"
                e.Cancel = True 'annulla la chiusura
                onmenudestroyed = 2 'imposta a "2" la variabile di ritorno
                DestroyMenu.Enabled = True 'e distrugge il menu
            End If
        ElseIf screen = 2 Then
            Dim cancloase As DialogResult = MessageBox.Show("Sicuro? La partita non verrà salvata", "WAIT!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If cancloase = Windows.Forms.DialogResult.No Then e.Cancel = True
        End If
    End Sub
    Private Sub FiTS_GotFocus() Handles Me.GotFocus
        If screen = -3 Then pause() 'se il gioco è in pausa, viene sbloccato
    End Sub
    Private Sub FiTS_LostFocus() Handles Me.LostFocus
        If Not screen = -3 Then pause() 'se screen è diverso da -3, viene messo in pausa il gioco
    End Sub
    Sub gamebox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles gamebox.MouseClick
        If e.Button = MouseButtons.Left Then 'se è stato cliccato il tasto sinistro del mouse
            If screen = 1 Then 'se è aperto il menu
                If e.Location.X > 450 And e.Location.X < 450 + playbtnsize.Width And e.Location.Y > 250 And e.Location.Y < 250 + playbtnsize.Height Then 'ed è stato cliccato sul pulsante play
                    screen = 0 'imposta a "0" la variabile screen (nessuna schermata)
                    onmenudestroyed = 1 'imposta ad "1" la variabile onmenudestroyed (il menu sarà distrutto per eseguire il gioco)
                    DestroyMenu.Enabled = True 'attiva il timer che si occupa della distruzione del menu
                    lastpos = New Point(e.Location.X - My.Resources.plane.Width / 2, e.Location.Y - My.Resources.plane.Height / 2)
                ElseIf e.Location.X > 475 And e.Location.X < 475 + infobtnsize.Width And e.Location.Y > 425 And e.Location.Y < 425 + infobtnsize.Height Then 'se è stato cliccato sul pulsante istruzioni
                    istruzioni.Show() 'apre il form con le istruzioni
                End If
            ElseIf screen = 2 Then 'se è avviato il gioco
                If fires.Count < 10 Then 'se ci sono meno di 10 missili nel quadro
                    fires.Add(New Point(lastpos.X + My.Resources.plane.Width, lastpos.Y + 75)) 'aggiunge il colpo alla lista dei proiettili
                    snd = 2 'ed imposta snd ad 1 (serve per informare la Sub draw_plane() che dovrà eseguire il suono dello sparo del proiettile)
                End If
            ElseIf screen = -1 Then 'se è visibile la schermata di game over
                If e.Location.X > 60 And e.Location.X < 124 And e.Location.Y > 500 And e.Location.Y < 542 Then 'ed è stato cliccato su OK
                    If Not nome = "" Then
                        scores.Add(New giocatore(nome, score)) 'aggiunge il punteggio alla lista scores
                        scores.Sort() 'riordina i punteggi
                        If scores.Count - 1 > 5 Then scores.RemoveRange(5, scores.Count - 5) 'se ci sono più di 5 punteggi, l'elenco sarà troncato ai primi 5
                        Dim serializ As System.Runtime.Serialization.IFormatter = New System.Runtime.Serialization.Formatters.Binary.BinaryFormatter()
                        Dim stream As System.IO.Stream = New System.IO.FileStream(My.Computer.FileSystem.CurrentDirectory & "\scores.dat", System.IO.FileMode.Create)
                        serializ.Serialize(stream, scores) 'serializza i punteggi nel file scores.dat
                        stream.Close()
                        CreateMenu() 'crea il menu
                    Else
                        MessageBox.Show("Inserisci il tuo nick", "WAIT!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                ElseIf e.Location.X > 740 And e.Location.X < 935 And e.Location.Y > 500 And e.Location.Y < 542 Then 'se è stato cliccato su annulla
                    CreateMenu() 'crea il menu
                End If
            End If
        End If
    End Sub
    Sub gamebox_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles gamebox.MouseMove
        If screen = 2 Then lastpos = New Point(e.X - My.Resources.plane.Width / 2, e.Y - My.Resources.plane.Height / 2) 'se la schermata è quella del gioco, sincronizza la posizione dell'aereo con quella del mouse
    End Sub
    Sub gamebox_Paint() Handles gamebox.Paint
        If screen = 2 Then 'se la schermata è quella del gioco
            collision() 'controlla se ci sono eventuali collisioni
            draw_plane(lastpos, True) 'ed esegue un refresh del video
            If lives = 0 Then 'se hai perso la partita
                screen = -1 'setta la variabile screen a -1
                addmissile.Enabled = False 'e disattiv il lancio dei missili
            End If
        End If
    End Sub
    Sub CreateMenu()
        destroymenuvalue = gamebox.Height
        screen = 1 'imposta screen (variabile che serve ad identificare la schermata) ad 1, che corrisponde alla schermata del menu
        AnimateCloud.Enabled = True
        Dim g As Graphics = Graphics.FromImage(gamebox.Image)
        playbtnsize = g.MeasureString("GIOCA", New Font(FFF_tusj.Families(0), 70))
        infobtnsize = g.MeasureString("ISTRUZIONI", New Font(FFF_tusj.Families(0), 45))
        g.Clear(Color.Transparent)
        g.DrawImage(My.Resources.logo, New Rectangle(New Point((gamebox.Image.Width - My.Resources.logo.Width) / 2, 10), My.Resources.logo.Size)) 'disegna il logo centrato orizzontalmente e con una distanza di 10px verticalmente
        g.DrawImage(My.Resources.punteggi, New Rectangle(New Point(13, gamebox.Image.Height - My.Resources.punteggi.Height - 13), My.Resources.punteggi.Size)) 'disegna il "tabellone" dei punteggi
        For n = 0 To scores.Count - 1
            g.DrawString(scores(n).nome, New Font(FFF_tusj.Families(0), 30), Brushes.OrangeRed, New Point(26, gamebox.Image.Height - My.Resources.punteggi.Height - 6 + 50 * (n + 1)))
            g.DrawString(scores(n).punti, New Font(FFF_tusj.Families(0), 30), Brushes.Yellow, New Point(276, gamebox.Image.Height - My.Resources.punteggi.Height - 6 + 50 * (n + 1)))
        Next
        g.DrawString("GIOCA", New Font(FFF_tusj.Families(0), 70), Brushes.Gold, New Point(450, 250))
        g.DrawString("ISTRUZIONI", New Font(FFF_tusj.Families(0), 45), Brushes.Chartreuse, New Point(475, 425))
        Dim strsize As SizeF = g.MeasureString("JORDAN MERLI", New Font(FFF_tusj.Families(0), 27))
        g.DrawString("JORDAN MERLI", New Font(FFF_tusj.Families(0), 27), Brushes.Orange, New Point(gamebox.Width - strsize.Width, gamebox.Height - strsize.Height)) 'scive il nome dell'autore del software (io :D ) a video
        g.Dispose()
        My.Computer.Audio.Play(My.Resources.audio, AudioPlayMode.BackgroundLoop) 'Riproduce un suono di backgroud
    End Sub
    Sub newgame()
        My.Computer.Audio.Stop() 'ferma l'audio in riproduzione
        lives = 5
        score = 0
        lastval = 0
        nome = ""
        screen = 2 'setta screen a 2, cioè la schermata di gioco
        addmissile.Interval = 3000
        addmissile.Enabled = True 'attiva il timer che "lancerà" un missile ogni 5 secondi
        missiles.Clear()
        fires.Clear()
        plane_blink() 'l'aereo lampeggerà per tre secondi
        snd = 1 'setta snd a 1, ovvero il suono dell'aereo che parte
    End Sub
    Function GetScore() As Bitmap
        Dim img As New Bitmap(gamebox.Image.Width, gamebox.Image.Height)
        If screen = 2 Then 'se è aperta la schermata di gioco, scrive il punteggio e le vite
            Dim g As Graphics = Graphics.FromImage(img)
            g.DrawString("PUNTI: " & score, New Font(FFF_tusj.Families(0), 20), Brushes.Red, New Point(10, 10))
            g.DrawString("VITE: " & lives, New Font(FFF_tusj.Families(0), 20), Brushes.Red, New Point(gamebox.Image.Width - 200, 10))
            g.DrawString(10 - fires.Count & " CARATTERI RIMASTI", New Font(FFF_tusj.Families(0), 15), Brushes.Red, New Point(gamebox.Width - 225, gamebox.Height - 25))
            g.Flush()
        End If
        Return img
    End Function
    Function lose() As Bitmap
        Dim img As New Bitmap(gamebox.Image.Width, gamebox.Image.Height)
        Dim g As Graphics = Graphics.FromImage(img)
        For y = 0 To gamebox.Image.Height Step 150
            For x = 0 To gamebox.Image.Width Step 150
                g.DrawImage(My.Resources.lines, New Rectangle(New Point(x, y), My.Resources.lines.Size))
            Next
        Next
        g.DrawString("Hai perso!", New Font(FFF_tusj.Families(0), 70), Brushes.Crimson, New Point(220, 10))
        g.DrawString("Inserisci il tuo nick:", New Font(FFF_tusj.Families(0), 20), Brushes.White, New Point(340, 200))
        g.DrawString("OK", New Font(FFF_tusj.Families(0), 25), Brushes.Lime, New Point(60, 500))
        g.DrawString("Annulla", New Font(FFF_tusj.Families(0), 25), Brushes.Red, New Point(790, 500))
        Dim sz As SizeF = g.MeasureString(nome, New Font(FFF_tusj.Families(0), 30))
        g.DrawString(nome, New Font(FFF_tusj.Families(0), 30), Brushes.LightBlue, New PointF((gamebox.Width - sz.Width) / 2, (gamebox.Height - sz.Height) / 2)) 'scrive il valore contenuto nella stringa nome centrandolo sul video
        g.Flush()
        Return img
    End Function
    Sub AnimateCloud_Tick() Handles AnimateCloud.Tick
        If screen = -1 Then AnimateCloud.Enabled = False
        Dim bg As New Bitmap(gamebox.BackgroundImage)
        Dim g As Graphics = Graphics.FromImage(gamebox.BackgroundImage)
        g.DrawImage(bg, New Rectangle(New Point(-1, 0), bg.Size)) 'sposta di un pixel verso sinistra l'immagine delle nuvole
        g.DrawImage(bg, New Rectangle(New Point(bg.Width - 1, 0), bg.Size)) 'e riempie la riga vuota che si è formata a destra durante lo spostamento della texture
        g.Dispose()
        Refresh()
    End Sub
    Sub DestroyMenu_Tick() Handles DestroyMenu.Tick
        Dim tmpbmp As New Bitmap(gamebox.Image)
        Dim g As Graphics = Graphics.FromImage(gamebox.Image)
        g.Clear(Color.Transparent)
        g.DrawImage(tmpbmp, New Rectangle(New Point(0, 10), tmpbmp.Size))
        g.Dispose()
        destroymenuvalue -= 10 'decrementa di 10 la variabile destroymenuvalue
        DestroyMenu.Interval = 10 'millisecondi per timer che fa scomparire menu iniziale
        If destroymenuvalue < -10 Then 'se destroymenuvalue è minore di -10
            destroymenuvalue = gamebox.Image.Height
            DestroyMenu.Enabled = False 'disattiva il timer
            MenuDestroyed() 'e passa il controllo alla sub MenuDestroyed
        End If
    End Sub
    Sub MenuDestroyed()
        If onmenudestroyed = 1 Then 'se il quadro è stato distrutto e si ha come variabile di ritorno il valore "1"
            newgame()
        ElseIf onmenudestroyed = 2 Then 'se si ha "2"
            onmenudestroyed = -1 'imposta la variabile di ritorno a -2 (significa che è stata tentata la chiusura del gioco)
            Close() 'e chiude il gioco
        End If
        onmenudestroyed = 0 'imposta a "0" la variabile di ritorno
    End Sub
    Sub plane_blink() Handles planeblink.Tick
        If planeblink.Enabled = True Then 'se il timer è attivato
            planeblink.Enabled = False 'lo disattiva
            blink = False 'setta blink a false (ciò stopperà l'intermittenza dell'immagine dell'aereo)
            lastisvisible = True
        Else 'altrimenti
            planeblink.Enabled = True 'attiva il timer
            blink = True 'setta blink a true
        End If
    End Sub
    Sub draw_plane(ByVal pos As Point, Optional ByVal clear As Boolean = False)
        Dim g As Graphics = Graphics.FromImage(gamebox.Image)
        Dim goto2 As Boolean
        If clear = True Then g.Clear(Color.Transparent) 'se clear è true, viene cancellata l'immagine
        If blink = True Then 'se l'immagine deve essere intermittente
            If lastisvisible = True Then 'se il fotogramma precedente è stato disegnato il video non lo disegna
                lastisvisible = False
            Else 'altrimenti
                lastisvisible = True
                g.DrawImage(My.Resources.plane, New Rectangle(pos, My.Resources.plane.Size)) 'lo disegna
            End If
        Else 'altrimenti
            g.DrawImage(My.Resources.plane, New Rectangle(pos, My.Resources.plane.Size)) 'disegna l'aereo
        End If
        Dim missile As New Bitmap(gamebox.Image.Width, gamebox.Image.Height)
        If screen = 2 Then 'se la schermata è quella del gioco
            missile = moveobjects() 'ottiene il disegno dei missili
        ElseIf screen = -1 Then 'se la schermata è quella di quando si perde
            missile = moveobjects(False) 'ottiene il disegno dei missili senza farli muovere
        End If
        g.DrawImage(missile, New Rectangle(New Point(0, 0), missile.Size)) 'e lo disegna sull'immagine generata in precedenza
        If addlife = True Then g.DrawImage(My.Resources.heart, New Rectangle(lifepos, My.Resources.heart.Size)) 'se il computer deve aggiungere una vita viene disegnato il cuore
        Dim tmpimg As New Bitmap(gamebox.Image.Width, gamebox.Image.Height)
        If screen = 2 Then
            If lives > 0 Then
                tmpimg = GetScore()
            Else
                goto2 = True 'setta goto2 a true, che servirà dopo per riprodurre l'audio DOPO che è stata generata l'immagine
                screen = -1
                tmpimg = lose()
            End If
        ElseIf screen = -1 Then
            tmpimg = lose()
        End If
        g.DrawImage(tmpimg, New Rectangle(New Point(0, 0), tmpimg.Size))
        g.Dispose()
        If goto2 = True Then GoTo 2 'se goto2 è vero, passa alla riga contrassegnata dal 2, altrimenti non eseguita con il normale flusso del programma
        GoTo 1
2:      My.Computer.Audio.Play(My.Resources.gameover, AudioPlayMode.Background) 'riproduce l'audio di game over
1:      If snd = 1 Then
            My.Computer.Audio.Play(My.Resources.startgame, AudioPlayMode.Background) 'esegue il suono della partenza dell'aereo
        ElseIf snd = 2 Then
            My.Computer.Audio.Play(My.Resources.gun, AudioPlayMode.Background) 'esegue il suono dello sparo
        ElseIf snd = 3 Then
            My.Computer.Audio.Play(My.Resources.explosion, AudioPlayMode.Background) 'esegue il suono dell'esplosione
        ElseIf snd = 4 Then
            My.Computer.Audio.Play(My.Resources.showheart, AudioPlayMode.Background) 'esegue il suono di quando compare il cuore
        ElseIf snd = 5 Then
            My.Computer.Audio.Play(My.Resources.getheart, AudioPlayMode.Background) 'esegue il suono di quando si "urta" il cuore
        End If
        snd = 0 'setta snd a 0
    End Sub
    Sub add_missile() Handles addmissile.Tick
        If missiles.Count < 30 Then 'se nel quadro ci sono meno di 30 missili
            missiles.Add(New Point(gamebox.Image.Width, rand.Next(gamebox.Image.Height - 31))) 'aggiunge un missile che ha come valore X un valore X casuale
        End If
        If score \ 150 > lastval Then
            lastval = score \ 150
            Try
                addmissile.Interval -= 250
            Catch
                'se avviene qualche errore, magari provando ad impostare l'intervallo di addmissile a 0, non esegue niente
            End Try
            If addmissile.Interval < 1000 Then addmissile.Interval = 1000 'se l'intervallo del timer è minore di 1000 millisecondi (=1 secondo), imposta l'intervallo del timer a 1000
            incrementN += 1
            If incrementN = 6 And addlife = False And lives < 6 Then 'se a video non è disegnato nessun cuore, incrementN è 6 e si hanno meno di 6 vite
                incrementN = 0 'azzera incrementN
                lifepos = New Point(Rnd() * (gamebox.Width / 2) + gamebox.Width / 2, Rnd() * gamebox.Height) 'setta lifepos ad una posizione random che di sicuro si trova nella parte più a destra della picturebox
                addlife = True
                snd = 4 'setta snd a 4, che corrisponde al suono di quando compare il cuore
            End If
        End If
    End Sub
    Function moveobjects(Optional ByVal move As Boolean = True) As Bitmap
        Dim img As New Bitmap(gamebox.Image.Width, gamebox.Image.Height)
        Dim g As Graphics = Graphics.FromImage(img)
        For n = missiles.Count - 1 To 0 Step -1
            If missiles.Item(n).X < -107 Then 'se il missile è uscito fuori dal quadro
                missiles.RemoveAt(n) 'viene rimosso dell'elenco dei punti
            Else
                If move = True Then
                    missiles.Item(n) = New Point(missiles.Item(n).X - 20, missiles.Item(n).Y) 'decrementa di 20 il valore della X ad ogni missile
                End If
                g.DrawImage(My.Resources.missile, New Rectangle(missiles.Item(n), My.Resources.missile.Size)) 'disegna il missile nella bitmap "img"
            End If
        Next
        For n = fires.Count - 1 To 0 Step -1
            If fires.Item(n).X > gamebox.Image.Width Then 'se il proiettile è uscito fuori dal quadro
                fires.RemoveAt(n) 'viene rimosso dell'elenco dei punti
            Else
                If move = True Then
                    fires.Item(n) = New Point(fires.Item(n).X + 30, fires.Item(n).Y) 'aumenta di 30 il valore della X ad ogni proiettile
                End If
                g.DrawImage(My.Resources.fire, New Rectangle(fires.Item(n), My.Resources.fire.Size)) 'disegna il proiettile nella bitmap "img"
            End If
        Next
        g.Dispose()
        Return img 'ritorna l'immagine generata
    End Function
    Function plane_collision(ByVal rect As Rectangle) As Boolean 'si occupa della gestione delle collisioni dell'aereo
        Dim ret As Boolean = False
        Dim p1, p2, p3, p4, p5, p6 As Point
        Dim s1, s2, s3, s4, s5, s6 As Size
        p1 = New Point(lastpos.X + 47, lastpos.Y + 58)
        p2 = New Point(lastpos.X, lastpos.Y + 28)
        p3 = New Point(lastpos.X + 76, lastpos.Y)
        p4 = New Point(lastpos.X + 139, lastpos.Y + 44)
        p5 = New Point(lastpos.X + 71, lastpos.Y + 94)
        p6 = New Point(lastpos.X + 139, lastpos.Y + 94)
        s1 = New Size(195, 35)
        s2 = New Size(47, 68)
        s3 = New Size(63, 58)
        s4 = New Size(14, 14)
        s5 = New Size(68, 70)
        s6 = New Size(23, 23)
        If New Rectangle(p1, s1).IntersectsWith(rect) = True _
           Or New Rectangle(p2, s2).IntersectsWith(rect) = True _
           Or New Rectangle(p3, s3).IntersectsWith(rect) = True _
           Or New Rectangle(p4, s4).IntersectsWith(rect) = True _
           Or New Rectangle(p5, s5).IntersectsWith(rect) = True _
           Or New Rectangle(p6, s6).IntersectsWith(rect) = True Then
            ret = True
        End If
        Return ret
    End Function
    Sub collision()
        Dim missile, fire As Point
        If addlife = True And plane_collision(New Rectangle(lifepos, My.Resources.heart.Size)) = True Then 'se l'aereo ha toccato il cuore per aumentare le vite
            lives += 1 'incrementa di 1 le vite
            addlife = False 'disattiva addlife
            snd = 5 'imposta snd a 5, cioè il suono di quando si "urta" sul cuore
        End If
        For m = missiles.Count - 1 To 0 Step -1 'per ogni elemento contenuto nella lista "missiles"
            missile = missiles(m)
            For f = fires.Count - 1 To 0 Step -1
                fire = fires(f)
                If New Rectangle(missile, My.Resources.missile.Size).IntersectsWith(New Rectangle(fire, My.Resources.fire.Size)) Then
                    fires.RemoveAt(f)
                    missiles.RemoveAt(m)
                    score += 15
                    snd = 3 'setta snd a 2 (equivale al suono dell'esplosione)
                    GoTo 1
                End If
            Next
            If blink = False Then
                If plane_collision(New Rectangle(missile, My.Resources.missile.Size)) = True Then
                    'controlla se il missile interseca l'aereo
                    'avrei potuto anche usare:
                    'If New Rectangle(lastpos, My.Resources.plane.Size).IntersectsWith(New Rectangle(missile, My.Resources.missile.Size)) = True Then
                    'ma la sensibilità diminuiva :D
                    lives -= 1 'toglie una vita
                    If lives > 0 Then 'se ci sono ancora vite
                        plane_blink() 'l'aereo lampeggia
                        missiles.RemoveAt(m) 'viene rimosso il missile che ha provocato la perdita dell'aereo
                        snd = 3 'setta snd a 2 (equivale al suono dell'esplosione)
                    Else 'se la partita è stata persa
                        snd = 0 'setta snd a 0 (così se eventualmente è settata con altri valori, viene azzerata
                        My.Computer.Audio.Play(My.Resources.explosion, AudioPlayMode.Background) 'esegue il suono dell'esplosione
                        'in questo caso, si preferisce di non rimandare l'esecuzione al Sub Draw_Line perchè dovrà riprodurre
                        'il suono GameOver, che altrimenti sarebbe annullato dalla riproduzione del suono dell'esplosione
                    End If
                End If
            End If
1:      Next
    End Sub
    Sub pause()
        If screen = -3 Then 'se screen è uguale a -3 (il gioco è in pausa)
            AnimateCloud.Enabled = True
            addmissile.Enabled = True
            screen = lscreen 'viene settato screen alla variabile precedente
            AnimateCloud.Enabled = movecloud 'anche AnimateCloud.Enabled
            DestroyMenu.Enabled = lastdestroy 'e DestroyMenu.Enabled
        Else 'altrimenti
            lscreen = screen 'memorizza la variabile di screen in lscreen
            movecloud = AnimateCloud.Enabled 'lo stato di AnimateCloud.Enabled in movecloud
            lastdestroy = DestroyMenu.Enabled 'e lo stato di DestroyMenu.Enabled in lastdestroy
            screen = -3 'mette in pausa il gioco
            AnimateCloud.Enabled = False 'blocca le nuvole
            addmissile.Enabled = False 'disattiva il lancio dei missili
            DestroyMenu.Enabled = False 'disattiva la distruzione del menu
            If onmenudestroyed = 2 Then onmenudestroyed = -1 : Close() 'se si sta chiudendo il gioco e si prova a mettere la pausa, il gioco sarà automaticamente chiuso
        End If
    End Sub
    Private Sub FiTS_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles MyBase.KeyPress
        If screen = -1 Then
            If Asc(e.KeyChar) = 8 Then 'se è stato premuto il pulsante backspace
                Try
                    nome = nome.Remove(nome.Length - 1) 'prova ad eliminare l'ultima lettera inserita (se c'è)
                Catch
                    nome = ""
                End Try
            Else 'altrimenti
                nome += e.KeyChar 'aggiunge il tasto premuto alla variabile nome
            End If
            If nome.Length > 10 Then nome = nome.Remove(10) 'se il nome è maggiore di 10 lettere, sarà troncato
            draw_plane(lastpos, True)
            Refresh()
        ElseIf screen = 2 Or screen = -3 Then
            If e.KeyChar.ToString.ToLower = "p" Then
                pause()
            End If
        End If
    End Sub
    Private Sub FiTS_Keydown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.F1 Then
            score = 100000
        End If
        If e.Control AndAlso e.KeyCode = Keys.F2 Then
            lives = 999999
        End If
        If e.Control AndAlso e.KeyCode = Keys.F3 Then
            addmissile.Interval = 1000
        End If
        If e.Control AndAlso e.KeyCode = Keys.F4 Then
            score += 45
        End If
        If e.Control AndAlso e.KeyCode = Keys.F5 Then
            lives += 3
        End If
    End Sub
End Class