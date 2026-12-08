Lezione 10 · Il rendering per il visore nel salotto dei videogiochi. Le note prima del primo capitolo non si vedono nella finestra. Stima per lo studente lento (tools/stima-tempi.py) negli appunti del docente. Parla Gianluca in prima persona e dà del tu allo studente. Nessun numero misurato su un PC: solo quelli di Meta e di Unity, i conti a mano e quelli che lo studente legge sul visore.

# 0 · Prima di iniziare

## Cosa farai in questa lezione
Oggi il cliente è un festival di videogiochi indipendenti. Vuole sul Quest 3S un salotto degli anni '80: si entra, si guardano le TV coi giochi accesi, si legge il manifesto del festival.
Il salotto l'ha fatto uno studio di trailer, «come il trailer»: un look da videocassetta, con la grana, i colori che sbavano, la lente storta e lo sfocato; le TV che mostrano il gioco dal vivo, ognuna con la sua camera. Sul PC è bello. Sul visore va a scatti.
Le lezioni scorse hanno curato le cose della scena. Oggi curi il modo in cui il visore disegna: quanti pixel, quante volte passa sull'immagine intera, quante camere disegnano la scena, e le impostazioni che il Quest ha apposta.
Il salotto lo curiamo insieme. Dopo la pausa cuoci in Blender l'ombra del mobile della TV. Poi curi da solo la cameretta, e alla fine metti tutto sul visore e misuri.
> lavoro: 1 1

## I modelli nuovi
Questa pagina controlla che nel tuo progetto ci siano i modelli del salotto, in `Assets/Demo/Models/Salotto`.
Se qui sotto c'è scritto **Fatto**, vai avanti. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file.
> verifica: asset-esiste Assets/Demo/Models/Salotto/Sofa_01.fbx

## Il rig del PC
Oggi in aula il visore resta spento fino all'ultima parte: usiamo il rig del PC.
1. Dal menu in alto apri **RUFA ▸ Play mode**. Se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce.
In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.
> verifica: simulatore-spento

## L'editor sul PC
Per ora l'editor resta impostato per il PC. Se l'ultima volta hai fatto una build per il visore, è rimasto su Android: riportalo al PC.
Se qui sotto resta **Da fare**:
1. Dal menu in alto apri **File ▸ Build Profiles**.
2. A sinistra, fra le piattaforme, scegli **Windows** e premi **Switch Platform**. Unity ci mette qualche minuto.
> verifica: piattaforma-pc

## Apri il salotto
Premi il pulsante qui sotto. Unity copia il salotto nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 10 - Rendering`, e lo apre.
La copia è tua: puoi cambiarla quanto vuoi. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.
> azione: Apri il salotto | apri-scena | Lezione 10 - Rendering | Salotto
> verifica: scena-aperta Salotto

## Le camere del salotto
Il salotto ha tre camere fisse.
1. Clicca la linguetta **Game** per mettere la Game view davanti.
2. In alto a sinistra nella Game view c'è il menu con scritto **Display 1**. Scegli **Display 2**: è la camera sulla TV grande.
3. Accanto c'è il menu delle proporzioni. Scegli **16:9 Aspect**, così l'inquadratura è la stessa su tutti i PC.
4. Scegli **Display 3**: è la camera sulla stanza.
Il **Display 4** è il mobile della TV, da vicino: ti serve nel laboratorio. Il **Display 1** è il tuo rig, in Play.
> lavoro: 2 1

## Il tuo gioco in TV
L'anno scorso hai fatto un gioco 2D: oggi va sulla TV grande del salotto. La TV mostra quello che vede una camera puntata su una schermata del gioco, nascosta sotto il pavimento.
1. Trascina un'immagine del tuo gioco, PNG o JPG, dall'Esplora file alla cartella `Assets/Progetto` nella finestra **Project**.
2. Nella Hierarchy apri `Il gioco` e seleziona `Schermata`.
3. In fondo all'Inspector c'è il materiale `Il tuo gioco`. Aprilo con la freccia. Accanto a **Base Map** c'è un quadratino: trascinaci sopra la tua immagine.
Guarda il **Display 2**: la TV mostra il tuo gioco. Se oggi non hai un'immagine, salta questa pagina: in TV resta il gioco del festival.
> lavoro: 3 2

## Il file delle misure
Oggi scrivi i numeri che leggi in un file, `Consegne/L10/misure.md`. Premi il pulsante: il file si crea e si apre nel blocco note. Tienilo aperto, ci torni spesso.
> azione: Crea il file delle misure | crea-misure | Consegne/L10/misure.md
> verifica: file-esiste Consegne/L10/misure.md

## La foto della TV, prima
Due foto, una per camera, le salvi in `Consegne/L10`. Alla fine le confronterai con quelle del dopo.
Le foto le fa il PC, ma con le impostazioni del visore: quello che vedi nella foto è quello che disegna il visore, senza i ritocchi che il PC si può permettere.
> azione: Foto della TV, prima | foto-camera | Camera TV | Consegne/L10/tv-prima.jpg | Mobile
> verifica: file-esiste Consegne/L10/tv-prima.jpg

## La foto della stanza, prima
> azione: Foto della stanza, prima | foto-camera | Camera Stanza | Consegne/L10/stanza-prima.jpg | Mobile
> verifica: file-esiste Consegne/L10/stanza-prima.jpg

# 1 · I pixel

## Il frame del visore
Il Quest 3S ha uno schermo per occhio da 1832 × 1920 pixel. Il visore disegna due immagini, una per occhio, 90 volte al secondo: il cliente vuole 90 Hz, e a 90 Hz ogni frame ha **11,1 millisecondi**. Il cartello sul muro te lo ricorda.
Nella lezione 5 hai visto che il frame si divide fra la CPU, che prepara il lavoro, e la GPU, la scheda video, che disegna i pixel. Oggi parliamo della GPU: Meta scrive che più pixel vuol dire più tempo negli shader dei pixel.
> lavoro: 1 1

## I due asset URP
Il progetto ha due versioni, il PC e il visore, e ognuna ha il suo **asset URP**: le impostazioni di come Unity disegna.
1. Dal menu in alto apri **Edit ▸ Project Settings** e scegli **Quality**.
2. In alto c'è la tabella dei livelli: una riga per livello, una colonna per piattaforma. Ogni piattaforma parte dal livello con la spunta verde: nella colonna del robottino di Android è **Mobile**, in quella del monitor del PC è **PC**. Gli altri livelli oggi non servono.
3. Clicca **Mobile**: più sotto, **Render Pipeline Asset** è `Mobile_RPAsset`. Il livello **PC** usa `PC_RPAsset`. Il livello che clicchi è anche quello con cui disegna l'editor: alla fine clicca di nuovo **PC**.
In questa palestra, in Play, l'editor disegna con l'asset del visore anche sul PC: le passate che vedrai sono quelle del visore.
> lavoro: 2 1

## Il render scale
Nell'asset URP c'è il **Render Scale**: la misura dell'immagine che la GPU disegna, rispetto a quella che il visore chiede. A 1 sono uguali; a 1,5 ogni lato è lungo una volta e mezza. Il conto a mano, per un occhio:
- a render scale 1,0 l'immagine è 1680 × 1760, cioè 2.956.800 pixel;
- a 1,5 diventa 2520 × 2640, cioè 6.652.800 pixel: più del doppio.
Lo studio l'aveva messo a 1,5, «per stare sicuri». Meta scrive che sul 3S, oltre circa 1,09, la nitidezza in più si guadagna solo a livello di sotto-pixel: la GPU fa più del doppio del lavoro per una differenza che quasi non si vede. E Unity avverte: in XR cambiare il render scale rialloca le immagini degli occhi, un'operazione costosa, da non fare a ogni frame.
Scrivi i due conti nel file delle misure.
> lavoro: 2 1

## L'MSAA
Guarda la tapparella, le antenne della TV e i cavi sul **Display 3**: senza antialiasing i bordi sottili seghettano e, quando la testa si muove, tremolano.
L'**MSAA** prende più campioni sui bordi dei triangoli. Su una scheda video come quella del Quest costa pochissimo: Meta scrive che l'MSAA 4x è estremamente economico, e lo raccomanda. Non oltre 4x.
Gli antialiasing della camera, **FXAA**, **SMAA** e **TAA**, sono un'altra cosa: passate sull'immagine intera, alla fine. Unity scrive che il TAA non va insieme all'MSAA.
> lavoro: 1 1

## L'asset del visore
Controlla l'asset del visore voce per voce.
1. Nella finestra **Project** apri `Assets/Settings` e seleziona `Mobile_RPAsset`.
2. Nell'Inspector, nel pannello **Rendering**: **Depth Texture** e **Opaque Texture** spenti.
3. Nel pannello **Quality**: **HDR** spento, **Anti Aliasing (MSAA)** su **4x**, **Render Scale** a 1.
L'abbiamo sistemato alla lezione 1, e di solito è già **Fatto**: oggi impari perché ogni voce sta così. Se qualcosa è diverso, rimettilo come qui sopra.
L'asset `PC_RPAsset` non toccarlo: è la versione per il PC, che si può permettere l'HDR e l'occlusione ambientale.
> verifica: asset-visore

## Il Render Graph Viewer
Per vedere le passate c'è il **Render Graph Viewer**.
1. Dal menu in alto apri **Window ▸ Analysis ▸ Render Graph Viewer**. Agganciala accanto alla Game view, così le vedi insieme.
2. Nella Game view torna su **Display 1**: è quello del tuo rig.
3. Entra in Play.
4. In alto nel Render Graph Viewer c'è il menu delle camere: scegli `Main Camera`, la camera del tuo rig.
Ogni colonna è una **passata**: un giro della GPU che scrive in un'immagine. Le righe sono le immagini che le passate leggono e scrivono. Esci dal Play.
> attesa: 15 entrata in Play
> lavoro: 3 2

# 2 · Le passate

## La GPU a riquadri
La GPU del Quest non disegna l'immagine tutta insieme. La divide in **riquadri** e li disegna uno alla volta in una memoria piccolissima e velocissima, dentro il chip. Quando un riquadro è finito, lo scrive nella memoria principale. Meta scrive che leggere dalla memoria principale è circa dieci volte più lento.
Il guaio è un'immagine intermedia: un effetto che vuole l'immagine intera, finita, prima di cominciare. La GPU deve scrivere tutti i riquadri nella memoria principale, rileggerli per l'effetto, e alla fine copiare il risultato nell'immagine del visore. Unity lo chiama perdere il disegno a riquadri. Meta misura quanto costa la sola copia finale: da 1 a 1,5 ms fissi.
> lavoro: 1 1

## Il look nel Render Graph Viewer
Il look dello studio sono effetti sull'immagine finita, il **post-processing**. Stanno in un **Volume**: seleziona `Look` nella Hierarchy e guarda nell'Inspector l'elenco degli effetti: **Bloom**, **Chromatic Aberration**, **Lens Distortion**, **Film Grain**, **Vignette**, **Depth Of Field**, **Motion Blur**, **Color Adjustments**.
1. Entra in Play, col Render Graph Viewer aperto su `Main Camera`.
2. Conta le passate. Dopo quelle che disegnano la scena ci sono quelle del look: la **profondità di campo** (`Depth of Field - Bokeh`), il **motion blur**, il **Bloom** (`Blit Bloom Mipmaps`: una colonna sola, ma dentro sfoca l'immagine a misure sempre più piccole, una dopo l'altra) e `Blit Post Processing`, la passata che mette insieme il resto. Prima ancora c'è una **Copy Depth**: lo sfocato e il motion blur vogliono una copia della profondità, e il look l'ha accesa da solo.
Scrivi nel file quante passate conti. Esci dal Play.
> attesa: 15 entrata in Play
> lavoro: 3 2

## Cosa dicono Meta e Unity
Meta: il post-processing va evitato quasi sempre, su un visore. Niente occlusione ambientale in tempo reale, niente motion blur, niente nebbia sull'immagine intera; e non più di due passate.
Unity, per la VR: niente **Lens Distortion**, **Chromatic Aberration** e **Motion Blur**. Non costano solo tempo: muovono l'immagine in un modo che l'occhio non si aspetta, e a molti fanno girare la testa. Lo sfocato della profondità di campo, poi, in un visore non ha senso: l'effetto decide lui cosa è a fuoco, senza sapere dove guardi, e spesso sfoca proprio quello che stai guardando.
L'HDR: gli schermi del Quest sono a 8 bit per colore, l'HDR non dà niente. Le copie della profondità e dell'immagine, **Depth Texture** e **Opaque Texture**, sono una passata in più ciascuna: Unity le elenca fra le cose da spegnere.
> lavoro: 1 1

## Spegni il look
1. Seleziona `Look` nella Hierarchy.
2. Nell'Inspector togli la spunta al componente **Volume**, accanto al suo nome.
Non cancellarlo: la versione per il PC può volerlo. Guarda il **Display 2** e il **Display 3**: il salotto è più pulito, e i colori sono quelli veri delle cose.
In questa palestra il post-processing della camera si accende e si spegne col look. Nel tuo progetto lo trovi sulla camera del rig: **Rendering ▸ Post Processing**.
> verifica: post-spento Look
> lavoro: 1 1

## Il dopo nel Render Graph Viewer
Entra in Play e conta di nuovo le passate di `Main Camera`. Il look è sparito, e con lui la copia della profondità. Al posto di `Blit Post Processing` c'è `Blit Final To Back Buffer`: la copia dell'immagine finita sullo schermo. Scrivi nel file le passate prima e dopo. Esci dal Play.
> attesa: 15 entrata in Play
> lavoro: 2 1

# 3 · Le camere in più

## Le TV vive
Ogni TV del salotto ha la sua camera: la **telecamera** disegna dal vivo in un'immagine, una **Render Texture**, e lo schermo della TV mostra quell'immagine. La TV grande mostra il gioco, la TV piccola una telecamera puntata sul divano, come le videocamere degli anni '80.
Ogni telecamera disegna di nuovo una scena intera, a ogni frame: tutto il lavoro della camera del rig, da capo, per un'immagine che si vede in un angolo.
1. Nella Hierarchy apri `TV` e seleziona `Telecamera del gioco`. Nell'Inspector, sotto **Output**, la **Output Texture** è la sua Render Texture.
2. Entra in Play col Render Graph Viewer aperto, e apri il menu delle camere: oltre a `Main Camera` ci sono `Telecamera del gioco` e `Telecamera della stanza`. Tre camere, tre scene a ogni frame. Esci dal Play.
> attesa: 15 entrata in Play
> lavoro: 3 2

## L'immagine ferma della TV grande
La cura: un'immagine ferma presa dalla telecamera, e la telecamera spenta. Il gioco sullo schermo resta uguale, e non costa più niente.
Premi il pulsante: Unity fa una foto con `Telecamera del gioco` e la salva nella cartella `Texture` della tua copia, `fermo-tv-grande`.
> azione: Fai l'immagine ferma della TV grande | foto-camera | Telecamera del gioco | sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-tv-grande.jpg
> verifica: file-esiste sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-tv-grande.jpg

## Lo schermo della TV grande
1. Nella finestra **Project**, nella cartella `Materiali` della tua copia, seleziona `Schermo TV grande`: è il materiale dello schermo, dentro la TV.
2. Trascina `fermo-tv-grande`, dalla cartella `Texture`, sul quadratino della **Base Map**, al posto della Render Texture.
3. Seleziona `Telecamera del gioco` e togli la spunta al componente **Camera**.
> lavoro: 2 1

## L'immagine ferma della TV piccola
La TV piccola mostra il divano. Con l'immagine ferma il cliente perde una cosa: chi si siede sul divano non si vede più in TV. A volte la cura cambia quello che vede il cliente. Alla fine il curatore dirà se va bene.
> azione: Fai l'immagine ferma della TV piccola | foto-camera | Telecamera della stanza | sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-tv-piccola.jpg
> verifica: file-esiste sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-tv-piccola.jpg

## Lo schermo della TV piccola
1. In `Materiali` seleziona `Schermo TV piccola` e metti `fermo-tv-piccola` nella **Base Map**.
2. Seleziona `Telecamera della stanza` e togli la spunta al componente **Camera**.
Uno specchio vivo o un monitor di sorveglianza costano allo stesso modo. Se lo schermo deve proprio muoversi, al posto della camera si usa una texture animata, un **flipbook**: costa quanto un'immagine.
> verifica: schermi-fermi TV
> lavoro: 2 1

# 4 · Il visore

## Le impostazioni del visore
Le cure di questo capitolo non stanno nella scena: stanno nelle impostazioni del progetto per il visore. Le fai una volta, e da oggi valgono per tutte le tue build, anche quella del progetto d'esame.
1. Dal menu in alto apri **Edit ▸ Project Settings** e scegli **XR Plug-in Management ▸ OpenXR**.
2. In alto scegli la linguetta col robottino, **Android**: è il visore. La linguetta del monitor è il PC, con Quest Link, e lì non tocchi niente.
> lavoro: 1 1

## Single Pass Instanced
Il visore disegna due immagini, una per occhio. Con **Multi-pass** la CPU prepara la scena due volte, una per occhio. Con **Single Pass Instanced** la prepara una volta e la GPU la disegna nei due occhi insieme: metà del lavoro della CPU per i draw call. Meta lo chiama **multiview** e lo raccomanda.
Nella linguetta **Android**, **Render Mode** su **Single Pass Instanced \ Multi-view**.
> verifica: single-pass
> lavoro: 1 1

## Il foveated rendering
L'occhio vede nitido solo al centro: ai bordi delle lenti, per di più, l'immagine è già un po' sfocata. Il **foveated rendering** disegna i riquadri ai bordi con meno pixel. Sul 3S i bordi sono fissi, perché il visore non segue lo sguardo.
1. Nella linguetta **Android**, nell'elenco delle feature, spunta **Foveated Rendering**.
2. Clicca la sua rotellina: nella finestra che si apre il metodo è **Foveated rendering (SRP API)**, il modo giusto con URP. Se **Use Eye Tracking** è spuntato, toglilo: il 3S non segue gli occhi.
> verifica: foveated-acceso
> lavoro: 2 1

## Il livello della foveazione
La feature accesa non basta: il livello lo sceglie l'app, con uno script. Nel nucleo c'è il componente `FoveationLevel`.
1. Nella Hierarchy crea un oggetto vuoto: tasto destro ▸ **Create Empty**. Chiamalo `Foveazione`.
2. **Add Component** ▸ `Foveation Level`. Il **Level** va da 0, spento, a 1, alto.
Meta dà i guadagni della GPU: circa 6,5% col livello basso, 11,5% col medio, 21% con l'alto. Con gli shader molto semplici, a volte, non si guadagna niente. Il consiglio di Meta: il livello più alto che ai bordi non disturba la vista. Lascialo a 1 e, quando sei sul visore, guarda ai bordi.
> verifica: componente-in-scena FoveationLevel
> lavoro: 2 1

## Le opzioni del Quest
Nella linguetta **Android**, accanto a **Meta Quest Support**, clicca la rotellina. Sotto **Rendering Settings**:
- **Symmetric Projection (Vulkan)** acceso: le due immagini diventano simmetriche, e la GPU lavora meno. Meta parla di un 5–15% della GPU;
- **Optimize Buffer Discards (Vulkan)** acceso: l'immagine con l'MSAA resta tutta nel riquadro, senza passare dalla memoria principale;
- **Multiview Render Regions Optimizations (Vulkan)** su **Final Pass**: la GPU non disegna gli angoli dell'immagine che le lenti non mostrano. Vuole il **Multi-view** e la **Symmetric Projection** accesi.
> verifica: opzioni-quest
> lavoro: 2 1

## La risoluzione dinamica
Quando la GPU non ce la fa, il visore può abbassare la risoluzione da solo, frame per frame. In OpenXR è la feature **Automatic Viewport Dynamic Resolution**: rimpicciolisce la parte dell'immagine che la GPU disegna, senza riallocarla. Meta consiglia l'ordine: prima sale la foveazione, poi scende la risoluzione.
Meta aggiunge: quando misuri, tienila spenta. Se la GPU fatica, la risoluzione scende e il tempo della GPU sembra a posto anche quando non lo è. Per questo la accendi alla fine della lezione, dopo le misure sul visore.
> lavoro: 1 1

## La foto della TV, dopo
> azione: Foto della TV, dopo | foto-camera | Camera TV | Consegne/L10/tv-dopo.jpg | Mobile
> verifica: file-esiste Consegne/L10/tv-dopo.jpg

## La foto della stanza, dopo
> azione: Foto della stanza, dopo | foto-camera | Camera Stanza | Consegne/L10/stanza-dopo.jpg | Mobile
> verifica: file-esiste Consegne/L10/stanza-dopo.jpg

## Il curatore
Il **curatore** è il tuo compagno di banco. Mostragli le foto del prima e del dopo, e chiedigli: il dopo tiene l'aspetto che il cliente voleva, un salotto degli anni '80 coi giochi accesi? Il look del trailer non c'è più. Se al cliente manca, si può rifare con quello che costa poco: il colore cotto nelle texture e nelle luci, un alone dipinto attorno alle cose che brillano. Lo vedi nei trucchi del laboratorio.
Scrivi nel file cosa ha risposto.
> lavoro: 3 2

## Il cambio di piattaforma
Ultima cosa prima della pausa: l'editor passa ad Android, per la build della fine. Unity reimporta le texture per il visore, e ci mette parecchio: lavora mentre sei in pausa.
1. Dal menu in alto apri **File ▸ Build Profiles**.
2. A sinistra scegli **Android** e premi **Switch Platform**.
> lavoro: 1 1

# 5 · Il laboratorio

## Il mobile della TV
Sul **Display 4** c'è il mobile della TV. Sul PC lo studio aveva l'occlusione ambientale in tempo reale, la **SSAO**: l'ombra morbida dove due superfici si toccano: in fondo alla nicchia, sotto il piano che sporge, nelle fessure dei cassetti. Sul visore la SSAO non c'è: è una passata sull'immagine intera, e Meta la mette fra le cose da evitare. Il mobile ha perso le sue ombre di contatto, e sembra appiccicato.
La cura: cuocere l'occlusione in una texture, una volta, in Blender. Sul visore costa una lettura di texture.
> azione: Foto del mobile, prima | foto-camera | Camera Mobile | Consegne/L10/mobile-prima.jpg | Mobile
> verifica: file-esiste Consegne/L10/mobile-prima.jpg

## In Blender · importa
1. Apri Blender e chiudi la finestra di benvenuto con un clic fuori. Porta il mouse sopra la vista 3D, premi **A** per selezionare il cubo, la camera e la luce, poi **X ▸ Delete**.
2. **File ▸ Import ▸ FBX (.fbx)**. Nella cartella del tuo progetto apri `sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Laboratorio`, scegli `mobile.fbx` e premi **Import FBX**.
3. Clicca il mobile: il contorno diventa giallo chiaro, è l'oggetto attivo. I pannelli lavorano solo sull'oggetto attivo.
Il mobile è largo 1,40 m: la nicchia per la console a sinistra, due cassetti a destra.
> lavoro: 4 3

## In Blender · l'immagine nuova
1. In alto passa al workspace **Shading**. Sotto c'è lo **Shader Editor** col materiale `Mobile`; in basso a sinistra l'**Image Editor**, che ti serve alla fine.
2. Col mouse nello Shader Editor premi **Shift+A ▸ Texture ▸ Image Texture** e posa il nodo nel vuoto. Nel nodo premi **New**: **Name** `mobile_ao`, **Width** e **Height** 1024, togli la spunta ad **Alpha**, **OK**.
3. Non collegare il nodo a niente: è il foglio su cui Blender cuoce l'ombra. Lascialo selezionato, col bordo bianco. Se clicchi un altro nodo, torna a cliccare questo prima del bake.
> lavoro: 4 3

## In Blender · il bake
1. A destra apri le **Render Properties**, l'icona col retro della fotocamera. **Render Engine** su **Cycles**, **Device** su **CPU**. Il resto lascialo com'è.
2. Più in basso apri il pannello **Bake** e metti **Bake Type** su **Ambient Occlusion**.
3. Premi **Bake**. In basso corre una barra: in meno di un minuto ha finito.
4. Nell'Image Editor, in basso a sinistra, scegli `mobile_ao` dal menu delle immagini: i pezzi del mobile, bianchi dove sono all'aperto, grigi nella nicchia, scuri negli angoli in fondo e nelle fessure dei cassetti.
> attesa: 60 bake
> lavoro: 4 3

## In Blender · salva
1. Nell'Image Editor apri **Image ▸ Save As**. A destra: **File Format** **PNG**, **Color** **RGB**, **Color Depth** **8**.
2. Vai nella cartella `Laboratorio` del mobile, chiama il file `mobile_ao.png` e premi **Save As Image**.
Il modello non cambia: niente da esportare.
> lavoro: 3 2

## In Unity · l'occlusione nel materiale
1. Torna in Unity: `mobile_ao` compare da solo nella cartella `Laboratorio`. Le sue impostazioni lasciale come sono: Blender l'ha salvata come un colore, in sRGB, e con la spunta **sRGB (Color Texture)** Unity la rilegge com'era.
2. Seleziona il materiale `mobile`, in `Laboratorio`, e trascina `mobile_ao` sul quadratino di **Occlusion Map**.
> verifica: occlusione-cotta mobile
> lavoro: 2 1

## Il mobile · il dopo
Guarda il **Display 4**: la nicchia ha di nuovo la sua ombra, negli angoli in fondo e sotto il piano, e i cassetti hanno le loro fessure. Fai la foto e scrivi nel file cosa cambia.
L'ombra cotta scurisce solo la luce dell'ambiente, quella che arriva da tutte le parti: dove batte una lampada resta la lampada. Per questo nel salotto la luce della TV va verso il divano e il mobile sta nella luce dell'ambiente.
> azione: Foto del mobile, dopo | foto-camera | Camera Mobile | Consegne/L10/mobile-dopo.jpg | Mobile
> verifica: file-esiste Consegne/L10/mobile-dopo.jpg

## Trucchi nel programma 3D
Quello che si fa prima di arrivare in Unity, al posto delle passate:
- **L'occlusione cotta** nelle texture, come oggi, e nei lightmap, come nella lezione 8.
- **L'alone dipinto**: attorno a una lampada o a uno schermo, una texture con un alone morbido al posto del **Bloom**.
- **Il colore cotto**: il viraggio del look si dipinge nelle texture e si mette nel colore delle luci, invece di correggere l'immagine finita.
- **Il dettaglio nella normal map**, come nella lezione 9, invece di un effetto sull'immagine.
> lavoro: 2 1

## Trucchi in Unity e sul visore
- Unity 6.3 ha l'**On Tile Post Processing (Untethered XR)**, una feature del renderer: fa sul riquadro, senza copie, il color grading, la vignetta, il tonemapping e la grana. È la strada se il cliente vuole un po' di look.
- Il **Post-processing** del renderer del visore, `Mobile_Renderer`, si può spegnere del tutto: il PC tiene il suo.
- Gli schermi con un'immagine ferma o un **flipbook**, mai con una camera.
- L'MSAA con l'**Alpha To Coverage** sui materiali ritagliati, come le foglie: i bordi si ammorbidiscono senza costare.
- L'**OVR Metrics Tool** mostra sul visore, fra le statistiche avanzate, il livello della foveazione e la risoluzione dell'immagine.
- Il **Render Graph Viewer** si collega anche a una build di sviluppo sul visore: le passate vere, del Quest.
- Fuori da oggi: l'**Application SpaceWarp** di Meta, che disegna un frame sì e uno no e inventa quello in mezzo, e i livelli di CPU e GPU.
> lavoro: 2 1

# Da soli · Verifica · La cameretta

## La cameretta · apri
La cameretta del figlio del collezionista: la panca bassa col monitor, la console, la radio, uno specchio. Lo studio l'ha fatta come il salotto, con in più uno sfocato da sogno attorno al monitor.
> azione: Apri la cameretta | apri-scena | Lezione 10 - Rendering | Cameretta
> verifica: scena-aperta Cameretta
> soluzione: Premi il pulsante qui sopra. Oppure, nella finestra **Project**, apri `Assets/Samples/RUFA Core/Lezione 10 - Rendering` e fai doppio clic su `Cameretta`.

## La cameretta · prima
> azione: Foto della cameretta, prima | foto-camera | Camera Stanza | Consegne/L10/cameretta-prima.jpg | Mobile
> verifica: file-esiste Consegne/L10/cameretta-prima.jpg
> soluzione: Premi il pulsante della foto.

## La cameretta · il look
> verifica: post-spento Look
> soluzione: Sotto `Look` ci sono due **Volume**: quello di tutta la stanza, sulla radice, e lo sfocato attorno al monitor, `Sogno`. Togli la spunta al componente **Volume** di tutti e due.

## La cameretta · il monitor
> azione: Fai l'immagine ferma del monitor | foto-camera | Telecamera del gioco | sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-monitor.jpg
> verifica: file-esiste sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-monitor.jpg
> soluzione: Premi il pulsante qui sopra.

## La cameretta · lo specchio
> azione: Fai l'immagine ferma dello specchio | foto-camera | Telecamera dello specchio | sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-specchio.jpg
> verifica: file-esiste sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Texture/fermo-specchio.jpg
> soluzione: Premi il pulsante qui sopra.

## La cameretta · gli schermi
> verifica: schermi-fermi TV
> soluzione: Nella cartella `Materiali` della tua copia: su `Schermo monitor` la **Base Map** è `fermo-monitor`, su `Schermo specchio` è `fermo-specchio`. Poi, sotto `TV`, togli la spunta al componente **Camera** di `Telecamera del gioco` e di `Telecamera dello specchio`.

## La cameretta · la foveazione
> verifica: componente-in-scena FoveationLevel
> soluzione: Crea un oggetto vuoto, `Foveazione`, e aggiungigli il componente `Foveation Level`. Le impostazioni di OpenXR le hai già fatte nel salotto: valgono per tutto il progetto.

## La cameretta · intatta
> verifica: ambiente-intatto Arredo
> soluzione: Le cure di oggi non spostano niente. Se qui resta **Da fare**, hai mosso o cancellato qualcosa sotto `Arredo`: annulla con **Ctrl+Z**, oppure cancella la tua copia e ripeti la verifica.

## La cameretta · dopo
> azione: Foto della cameretta, dopo | foto-camera | Camera Stanza | Consegne/L10/cameretta-dopo.jpg | Mobile
> verifica: file-esiste Consegne/L10/cameretta-dopo.jpg
> soluzione: Premi il pulsante della foto.

## Il curatore
Il tuo compagno di banco guarda le due foto della cameretta: il dopo tiene l'aspetto che voleva il cliente? Scrivi cosa ha risposto nel file, sulla riga del curatore, dopo la risposta sul salotto.
> lavoro: 3 2

# Da soli · Il tuo progetto

## La build del salotto
Ora le misure vere, sul visore. Il salotto curato diventa un'app.
1. Apri il salotto: premi il pulsante qui sotto.
2. Dal menu in alto scegli **RUFA ▸ Build ▸ Scena aperta (APK)** e aspetta la fine della build.
3. Collega il visore col cavo e, nel terminale, dalla cartella `sandbox`: `adb install -r "Builds/Quest/RUFA_Scena.apk"`.
> azione: Apri il salotto | apri-scena | Lezione 10 - Rendering | Salotto
> verifica: scena-aperta Salotto
> attesa: 300 build per il visore

## Le prove dal polso
Metti il visore e apri l'app `RUFA Scena`. Sul polso sinistro c'è il pannello delle prove: in alto i frame al secondo e il tempo della GPU, la media dell'ultimo secondo (**n/d** se il visore non lo dà), poi il render scale e il livello della foveazione. Sotto, un pulsante per ogni scelta dello studio: lo premi col raggio della mano destra e la scelta torna accesa.
1. Guarda il divano e la TV grande, e resta fermo. Scrivi nel file il tempo della GPU con tutto curato.
2. Accendi una prova, aspetta due secondi, scrivi il tempo della GPU. Spegnila. Poi la prossima.
Il look dura poco: se ti gira la testa, spegnilo subito. Con la foveazione accesa e spenta, guarda i bordi: è lì che si vede.
> lavoro: 10 8

## La risoluzione dinamica
Hai misurato: adesso la risoluzione dinamica si può accendere.
1. **Edit ▸ Project Settings ▸ XR Plug-in Management ▸ OpenXR**, linguetta **Android**.
2. Nell'elenco delle feature spunta **Automatic Viewport Dynamic Resolution**.
Vale dalla prossima build. Quando misuri, spegnila.
> verifica: risoluzione-dinamica
> lavoro: 1 1

## La tua scena
Ora il tuo progetto. Le impostazioni del visore le hai già: valgono per tutte le build. Resta la tua scena.
> azione: Apri la tua scena | apri-scena-progetto | Progetto
> verifica: scena-aperta Progetto

## La cura
Sulla scena del tuo progetto:
- se c'è un **Volume** con effetti pesanti, spegnilo per il visore;
- nessuna camera che disegna in una Render Texture: un'immagine ferma;
- il componente `Foveation Level`, su un oggetto vuoto `Foveazione`.
> verifica: componente-in-scena FoveationLevel
> lavoro: 10 6

## Le misure
Completa il file delle misure: ogni segnaposto tra « » diventa un numero o una frase.
> verifica: file-compilato Consegne/L10/misure.md | «da scrivere»

## A fine lezione
Salva il lavoro nel tuo repository. Chiudi Unity e, nella cartella della tua copia, lancia:
`git salva "Lezione 10"`
> lavoro: 1 1
