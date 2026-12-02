Lezione 9 · Le texture nel vicolo dei murales. Le note prima del primo capitolo non si vedono nella finestra. Stima per lo studente lento (tools/stima-tempi.py): capitoli insieme 0-4 circa 98', il laboratorio (capitolo 5) circa 53', verifica circa 45'. La giornata è negli appunti del docente. Parla Gianluca in prima persona e dà del tu allo studente. Nessun numero misurato su un PC: solo quelli di Meta e di Unity, i conti a mano e il brief del cliente.

# 0 · Prima di iniziare

## Cosa farai in questa lezione
Oggi il cliente è un festival di street art. Ha fatto dipingere i murales in un vicolo della città e lo vuole sul Quest 3S: chi non può venire lo percorre col visore e guarda i murales da vicino.
Il vicolo l'ha preparato uno studio che fa render per il cinema, con tutte le texture «al massimo, per stare sicuri»: grandissime, senza compressione e senza mipmap, «perché sfocano». Sul visore la memoria è una sola, per il sistema, l'app e la scheda video, e le texture se la mangiano.
Oggi impari a **curare le texture**: pixel dove l'occhio guarda, compressione, mipmap. Stesso aspetto, molta meno memoria.
L'ingresso del vicolo lo curiamo insieme. Dopo la pausa rifai in Blender le UV di una centralina, che spreca quasi tutta la sua texture. Poi curi da solo le saracinesche, il cancello e la scala antincendio.
> lavoro: 1 1

## I modelli nuovi
Questa pagina controlla che nel tuo progetto ci siano i modelli del vicolo, in `Assets/Demo/Models/Vicolo`.
Se qui sotto c'è scritto **Fatto**, vai avanti. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file. Unity Hub deve essere aperto: il progetto deve riscaricare i suoi package.
> verifica: asset-esiste Assets/Demo/Models/Vicolo/street_rat.fbx

## Il rig del PC
Oggi il visore resta spento: usiamo il rig del PC.
1. Dal menu in alto apri **RUFA ▸ Play mode**. Se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce.
In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.
> verifica: simulatore-spento

## L'editor sul PC
L'editor resta impostato per il PC. Se l'ultima volta hai fatto una build per il visore, è rimasto su Android: riportalo al PC.
Se qui sotto resta **Da fare**:
1. Dal menu in alto apri **File ▸ Build Profiles**.
2. A sinistra, fra le piattaforme, scegli **Windows** e premi **Switch Platform**. Unity ci mette qualche minuto.
> verifica: piattaforma-pc

## Apri il vicolo
Il vicolo ha quattro tratti, e ogni tratto è una scena: l'ingresso, le saracinesche, il cancello e la scala antincendio. Un gioco fa lo stesso: carica un pezzo alla volta, e la memoria che conta è quella del pezzo caricato.
Premi il pulsante qui sotto. Unity copia il vicolo nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 09 - Texture`, e apre l'ingresso. Ci mette un po': le texture sono tante e grandi, e questo è già un indizio.
La copia è tua: puoi cambiarla quanto vuoi. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.
> azione: Apri il vicolo | apri-scena | Lezione 09 - Texture | Ingresso
> verifica: scena-aperta Ingresso

## Le camere del tratto
Ogni tratto ha due camere fisse.
1. Clicca la linguetta **Game** per mettere la Game view davanti.
2. In alto a sinistra nella Game view c'è il menu con scritto **Display 1**. Scegli **Display 2**: è la camera da vicino, sul murale.
3. Accanto c'è il menu delle proporzioni. Scegli **16:9 Aspect**, così l'inquadratura è la stessa su tutti i PC.
4. Scegli **Display 3**: è la camera da lontano, giù per il vicolo.
Nell'ingresso c'è anche il **Display 4**: la centralina, da vicino. Ti serve nel laboratorio. Il **Display 1** è il tuo rig, in Play.
> lavoro: 2 1

## Il tuo murale
Sul muro a sinistra, in fondo, il festival ha lasciato un muro libero. È per te. Se hai un tuo disegno, una tua grafica o una tua foto, mettila lì.
1. Trascina il file della tua immagine, PNG o JPG, dall'Esplora file alla cartella `Assets/Progetto` nella finestra **Project**.
2. Nella Hierarchy apri `Il tuo murale` e seleziona `Muro libero`.
3. In fondo all'Inspector c'è il materiale `Il tuo murale`. Aprilo con la freccia. Accanto a **Base Map** c'è un quadratino: trascinaci sopra la tua immagine.
Poi seleziona la tua immagine nella finestra **Project**: Unity l'ha importata da solo con **Max Size** 2048, la compressione e le mipmap. Di serie fa quasi tutto giusto: il guaio è chi mette tutto al massimo. Se oggi non hai un'immagine, salta questa pagina.
> lavoro: 3 2

## Il file delle misure
Oggi scrivi i numeri che leggi in un file, `Consegne/L09/misure.md`. Premi il pulsante: il file si crea e si apre nel blocco note. Tienilo aperto, ci torni spesso.
> azione: Crea il file delle misure | crea-misure | Consegne/L09/misure.md
> verifica: file-esiste Consegne/L09/misure.md

# 1 · Quanto pesa una texture

## Il file e la memoria
Una texture sul disco è un file JPG o PNG: compresso per occupare poco. La scheda video però non sa leggere un JPG. Unity lo trasforma in un formato che la scheda video legge così com'è, e quel formato occupa memoria mentre il gioco gira.
Senza compressione ogni pixel occupa un byte per colore: 3 byte per rosso, verde e blu, 4 se c'è anche il canale alfa, la trasparenza. Un file da pochi MB sul disco diventa decine di MB in memoria.
> lavoro: 1 1

## Il conto a mano
Facciamo il conto del topo. La sua texture è 4096 × 4096 pixel, un JPG senza alfa:
4096 × 4096 × 3 byte = 50.331.648 byte, cioè **48 MB**.
Con l'alfa sarebbero 4 byte per pixel, 64 MB. Meta scrive proprio così: «una sola texture 4k occupa 67 MB, senza contare le mipmap». I conti tornano: Meta conta il MB come un milione di byte, Unity come 1024 × 1024.
Il topo è lungo quindici centimetri, e quella texture pesa quanto un murale. Scrivi il conto nel file delle misure.
> lavoro: 1 1

## La memoria del visore
Il Quest 3S ha 8 GB, e una parte la tiene il sistema. Meta dà il limite: un'app può usare al massimo **5,75 GB**, scheda video compresa. Oltre, il sistema la chiude e il giocatore si ritrova fuori dal gioco. Ogni MB di texture è un MB in meno per tutto il resto.
Meta aggiunge due cose. Su un visore una texture più grande di 2048 × 2048 è già troppo. E le texture comprate online arrivano spesso a risoluzioni sprecate per un visore.
> lavoro: 1 1

## Read/Write
Lo studio ha acceso anche **Read/Write** su tutte le texture, «per sicurezza». Con quella spunta Unity tiene una seconda copia della texture, che uno script può leggere e modificare. Unity e Meta dicono la stessa cosa: raddoppia la memoria.
Nel vicolo nessuno script legge le texture. Il topo, con **Read/Write**, pesa 96 MB.
> lavoro: 1 1

## Il peso nell'Inspector
1. Nella finestra **Project** apri `Assets/Samples/RUFA Core/Lezione 09 - Texture/Texture/Ingresso` e seleziona `street_rat_diff`, il colore del topo.
2. In fondo all'Inspector c'è l'anteprima. Sotto l'anteprima Unity scrive le dimensioni, il formato e il peso.
Il formato è **RGB24**: nessuna compressione, 3 byte per pixel. Attenzione: l'editor è impostato per il PC, e l'Inspector ti dice il peso sul PC. Finché la texture non è compressa, sul visore il peso è lo stesso. Dopo la cura no: il PC e il visore usano formati diversi.
> lavoro: 1 1

## Il metro
Per sapere quanto pesano sul visore tutte le texture della scena aperta c'è un metro.
1. Dal menu in alto apri **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)**.
2. Nella **Console** compare una tabella: una riga per texture, dalla più pesante, con la dimensione e il formato sul visore. In fondo, il totale.
Il metro conta anche la copia di **Read/Write**: per questo il topo, che nell'Inspector pesa 48 MB, nella tabella ne pesa 96.
Il cartello all'imbocco del vicolo dice il budget del cliente: quanti MB di texture può usare questo tratto sul visore. Scrivi il totale nel file delle misure, accanto a «prima».
> lavoro: 1 1

## La foto da vicino, prima
Due foto, una per camera: il murale da vicino e il vicolo da lontano. Le salvi in `Consegne/L09`, accanto al file delle misure. Alla fine le confronterai con quelle del dopo.
> azione: Foto dell'ingresso da vicino, prima | foto-camera | Camera Vicino | Consegne/L09/ingresso-vicino-prima.jpg
> verifica: file-esiste Consegne/L09/ingresso-vicino-prima.jpg

## La foto da lontano, prima
> azione: Foto dell'ingresso da lontano, prima | foto-camera | Camera Lontano | Consegne/L09/ingresso-lontano-prima.jpg
> verifica: file-esiste Consegne/L09/ingresso-lontano-prima.jpg

# 2 · Comprimere

## I blocchi
La scheda video ha i suoi formati compressi. Dividono la texture in **blocchi** di pixel, per esempio 6 × 6, e scrivono ogni blocco in pochi byte. La scheda video li legge così come sono, senza decomprimerli. Unity aggiunge un vantaggio: una texture compressa usa solo una parte della **banda**, cioè dei dati che la scheda video legge dalla memoria a ogni frame.
Sul Quest il formato è l'**ASTC**. Meta lo scrive chiaro: preferisci i formati ASTC. Ogni blocco ASTC occupa 16 byte, qualunque sia la sua misura:
- 4 × 4: 1 byte per pixel, la qualità più alta;
- 6 × 6: meno di mezzo byte per pixel, la via di mezzo;
- 8 × 8: un quarto di byte per pixel, per le cose lontane.
Il topo in ASTC 6 × 6 pesa circa un settimo di prima. La regola di Unity: scegli il formato con meno bit per pixel che ti dà ancora la qualità che vuoi.
> lavoro: 1 1

## Le tre qualità
Non devi scegliere il blocco a mano. Nell'Inspector di una texture, nella scheda **Default**, c'è **Compression**:
- **Normal Quality**: sul visore ASTC 6 × 6, sul PC DXT;
- **High Quality**: sul visore ASTC 4 × 4, sul PC BC7;
- **Low Quality**: sul visore ASTC 8 × 8.
La scheda col robottino, **Android**, serve per le eccezioni: con la spunta **Override For Android** scegli un formato preciso solo per il visore. Il consiglio che Arm dà sul blog di Meta: parti da 5 × 5 o 6 × 6, e sali di blocco per le cose che si vedono piccole. Il **Crunch** non serve: Unity scrive che non cambia la memoria mentre il gioco gira.
> lavoro: 1 1

## Comprimi la strada
Le texture della strada sono le stesse in tutti e quattro i tratti: le curi una volta, qui.
1. Nella finestra **Project** apri `Texture/Strada`.
2. Clicca la prima texture, poi **Shift**+clic sull'ultima: sono tutte selezionate, e l'Inspector le cambia insieme.
3. Nella scheda **Default** metti **Compression** su **Normal Quality**.
4. Premi **Apply**, in fondo. Unity ci mette qualche secondo per texture.
> verifica: texture-compresse Strada
> lavoro: 1 1

## Comprimi gli oggetti
Fai lo stesso con tutte le texture di `Texture/Ingresso`: **Compression** su **Normal Quality**, poi **Apply**.
Comprimi anche la texture della centralina, in `Laboratorio`: la sua cura vera arriva dopo la pausa.
> verifica: texture-compresse Oggetti
> lavoro: 1 1

## I murales
I murales sono quello che il visitatore guarda da vicino: per loro la qualità più alta.
Seleziona le texture di `Texture/Murales`, metti **Compression** su **High Quality** e premi **Apply**. Sul visore diventano ASTC 4 × 4.
> verifica: texture-compresse Murales
> lavoro: 1 1

## Le normal map e le mappe dei dati
Una **normal map** è la texture che finge i rilievi: i mattoni, le saldature, le ammaccature. Non contiene colori ma direzioni, e Unity la deve sapere tale. Lo studio l'ha importata come un'immagine qualunque.
1. Nella barra di ricerca della finestra **Project** scrivi `nor_gl`: restano solo le normal map, quelle della strada e quelle dell'ingresso. Cliccane una e premi **Ctrl+A** per selezionarle tutte. Con **Shift**+clic in una cartella prenderesti anche i colori.
2. In cima all'Inspector metti **Texture Type** su **Normal map** e premi **Apply**.
Anche il materiale te lo segnala: sotto la casella **Normal Map** compare il pulsante **Fix Now**.
Le texture che finiscono con `_metallo` dicono quanto la superficie è di metallo e quanto è lucida: sono dati, non colori. Cercale scrivendo `metallo`, selezionale, togli la spunta a **sRGB (Color Texture)** e premi **Apply**. Alla fine cancella la ricerca. Con la spunta, Unity le correggerebbe come un colore e i numeri verrebbero sbagliati.
> verifica: normal-map-giuste Oggetti
> lavoro: 2 1

## Le normal map della strada
Questa pagina controlla le normal map della strada, che hai già sistemato con la ricerca `nor_gl`. Lasciate come immagini, scuriscono e sporcano i muri in tutti e quattro i tratti.
> verifica: normal-map-giuste Strada
> lavoro: 1 1

## Spegni Read/Write
Seleziona tutte le texture di `Texture/Strada`, `Texture/Ingresso`, `Texture/Murales` e la centralina. Apri la tendina **Advanced**, togli la spunta a **Read/Write** e premi **Apply**.
> lavoro: 1 1

# 3 · Le dimensioni giuste

## La densità
La **densità** è quanti pixel di texture stanno su un metro di superficie. Poly Haven la scrive per ogni modello che pubblica. Con le texture a 8K, il topo ha 69.523 pixel per metro. L'auto sotto il telo, nel cancello, ne ha 1.302: cinquanta volte meno.
È questa la densità **incoerente**: il topo, che quasi nessuno guarda, è nitidissimo; l'auto, la cosa più grande del vicolo, sarebbe la più sfocata.
> lavoro: 1 1

## Quanti pixel vede il visore
Meta dà il numero del Quest 3S: **20 pixel per grado**. Un metro, visto da un metro di distanza, occupa circa 57 gradi del tuo campo visivo: il visore gli dedica circa 1150 pixel. Da due metri la metà.
Quindi una texture più fitta di quello che il visore mostra dal punto più vicino a cui arrivi è memoria buttata: quei pixel non li vede nessuno. Meta lo dice così: se una cosa sta sempre alla stessa distanza, puoi scegliere la risoluzione perfetta. Unity: usa l'impostazione più bassa che si vede ancora bene.
Il brief del festival per gli oggetti del vicolo: **da 150 a 2400 pixel per metro**. Ti puoi chinare fino a mezzo metro, e da lì il visore ne mostra circa 2300.
> lavoro: 1 1

## Il metro della densità
1. Nella Hierarchy seleziona `Oggetti`.
2. Dal menu in alto apri **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**.
Nella **Console** compare ogni oggetto con la sua densità sul visore. Se un oggetto ha più parti, i numeri sono più di uno.
La densità dipende dalla **Max Size**: dimezzi la **Max Size**, dimezzi la densità.
> lavoro: 1 1

## Il topo scende
Per ogni oggetto fuori dal brief cambia la **Max Size** delle sue texture, nella scheda **Default**, e premi **Apply**. Poi misura di nuovo.
Comincia dal topo: scendi di potenza di due in potenza di due, 2048, 1024, 512, 256, finché la sua densità non entra nel brief. Fai lo stesso con le altre texture troppo fitte. La normal map di un oggetto può stare alla stessa misura del suo colore.
Curare non vuol dire solo rimpicciolire: un oggetto troppo rado si alza. Lo vedrai nel cancello.
> verifica: densita Oggetti | 150 | 2400
> lavoro: 3 2

## La strada
Le texture della strada si ripetono: l'asfalto ogni due metri, l'intonaco e i mattoni ogni metro e mezzo. A 1024 l'asfalto ha già 512 pixel per metro, dentro il brief. E la strada sta in tutti e quattro i tratti: pesa su tutti e quattro i budget.
Seleziona le texture di `Texture/Strada`, metti la **Max Size** a 1024 e premi **Apply**.
> lavoro: 1 1

## I murales nitidi
Per i murales la regola è un'altra: devono restare nitidi da un metro o due. Il brief: **da 250 a 1200 pixel per metro**, e Meta ti ricorda che sul visore oltre 2048 è troppo.
Seleziona `Murales`, misura la densità, e metti la **Max Size** delle texture di `Texture/Murales` a 2048.
> verifica: densita Murales | 250 | 1200
> lavoro: 2 1

# 4 · Le mipmap

## Cosa sono
Le **mipmap** sono copie della texture sempre più piccole: metà, un quarto, un ottavo, fino a un pixel. Una cosa lontana la scheda video la legge dalla copia della sua misura.
Unity: le mipmap rendono il disegno più veloce e tolgono gli artefatti; costano il 33% di memoria in più. Senza, da lontano la scheda video salta i pixel a caso: la texture tremola e fa righe strane, l'**aliasing**. In VR, scrive Meta, cambia distanza il 99,9% delle texture, e fra le regole per risparmiare banda mette questa: usa sempre le mipmap per le texture del gioco. Senza mipmap resta solo la UI che non cambia misura.
> lavoro: 1 1

## Accendile
1. Seleziona tutte le texture di `Texture/Ingresso` e la centralina.
2. Apri la tendina **Advanced** e metti la spunta a **Generate Mipmap**.
3. Premi **Apply**.
> verifica: mipmap-accese Oggetti
> lavoro: 1 1

## La strada da lontano
Fai lo stesso con le texture di `Texture/Strada`. Poi guarda il **Display 3**: l'asfalto e i mattoni in fondo al vicolo non tremolano più.
> verifica: mipmap-accese Strada
> lavoro: 1 1

## I murales da lontano
E con quelle di `Texture/Murales`.
> verifica: mipmap-accese Murales
> lavoro: 1 1

## Il filtro
Il **Filter Mode** decide come la scheda video mescola i pixel vicini. Meta: il filtro **Trilinear** di solito è una buona idea in VR, perché passa dolcemente da una mipmap all'altra.
L'asfalto si vede di sbieco, e di sbieco una texture si sfoca. Lì aiuta l'**Aniso Level**, il filtro anisotropico. Meta lo concede con misura: un solo campionamento anisotropico per pixel. Quindi solo il colore dell'asfalto, non la sua normal map.
Prova: seleziona il colore dell'asfalto, `asphalt_02_diff`, metti **Aniso Level** a 2, poi a 4, poi a 8, e guarda ogni volta il **Display 3**. Meta non dà un numero: scegli tu il più basso che basta.
> lavoro: 2 1

## La memoria del dopo
Rilancia il metro: **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)**. Scrivi il totale nel file delle misure, accanto a «dopo». Il cartello dice **50 MB**: devi starci dentro, senza cancellare né spostare niente.
Se non ci stai, nella tabella cerca le texture più pesanti: forse una ha ancora **Read/Write**, o una **Max Size** più grande di quella che serve.
> verifica: texture-al-massimo 50 | Oggetti | Strada | Murales | Laboratorio
> lavoro: 2 1

## La foto da vicino, dopo
> azione: Foto dell'ingresso da vicino, dopo | foto-camera | Camera Vicino | Consegne/L09/ingresso-vicino-dopo.jpg
> verifica: file-esiste Consegne/L09/ingresso-vicino-dopo.jpg

## La foto da lontano, dopo
> azione: Foto dell'ingresso da lontano, dopo | foto-camera | Camera Lontano | Consegne/L09/ingresso-lontano-dopo.jpg
> verifica: file-esiste Consegne/L09/ingresso-lontano-dopo.jpg

## Il curatore
Il **curatore** è il tuo compagno di banco. Mostragli le due foto da vicino senza dirgli qual è la curata, e chiedigli di indovinare. Se non ci riesce, la cura è perfetta: stesso aspetto, molta meno memoria. Se vede il murale sfocato o a quadretti, hai esagerato: torna indietro di una **Max Size**.
Poi le due foto da lontano. Qui la curata si riconosce: è più pulita, senza tremolio. Scrivi nel file cosa ha risposto.
Una cosa da sapere: le foto le fa il PC, coi formati del PC. L'ASTC lo vedi davvero solo sul visore.
> lavoro: 3 2

# 5 · Il laboratorio

## La centralina
Sul **Display 4** c'è la centralina elettrica, contro il muro a sinistra, in fondo al vicolo. Il suo colore viene da una texture 4096 × 4096. Ma della texture usa pochissimo: il resto è vuoto, pixel pagati e mai visti. E il retro, contro il muro, che nessuno vede, ha più pixel del davanti.
Prima la foto, poi in Blender.
> azione: Foto della centralina, prima | foto-camera | Camera Centralina | Consegne/L09/centralina-prima.jpg
> verifica: file-esiste Consegne/L09/centralina-prima.jpg

## Le UV che sprecano
Le **UV** dicono dove va ogni pezzo della superficie sulla texture: ogni pezzo staccato è un'**isola**. Le regole per una texture che non spreca:
- tutte le isole con la stessa densità: nessun pezzo più nitido degli altri per caso;
- più spazio a quello che si guarda, quasi niente a quello che non si vede;
- un **margine** fra le isole: il manuale di Blender lo spiega col filtro delle texture e con le mipmap, che altrimenti mescolano i colori di due isole vicine;
- il quadrato pieno: lo spazio vuoto pesa come quello usato.
Nel file delle misure scrivi a occhio quanto spazio usano le UV della centralina.
> lavoro: 2 1

## In Blender · importa
1. Apri Blender. Nella scena nuova seleziona il cubo, la camera e la luce, e premi **Canc**.
2. **File ▸ Import ▸ FBX (.fbx)**. Scegli `Assets/Samples/RUFA Core/Lezione 09 - Texture/Laboratorio/centralina.fbx`, nella cartella del tuo progetto.
3. Clicca la centralina: Blender la importa già selezionata, ma per i passi che seguono deve essere anche l'oggetto attivo, con il contorno più chiaro.
4. In alto passa al workspace **UV Editing**: a sinistra l'editor delle UV, a destra la centralina. Blender entra da solo in **Edit Mode**.
> lavoro: 4 3

## In Blender · la mappa nuova
1. Con la centralina selezionata, a destra apri le **Object Data Properties**, l'icona verde a triangolo.
2. Nel pannello **UV Maps** premi **+**: Blender copia la mappa e chiama la copia `UVMap.001`. È già evidenziata: da adesso lavori su lei.
3. Accanto a ogni mappa c'è l'icona di una macchina fotografica: resta sulla mappa vecchia, `UVMap`. Non toccarla: è la mappa da cui il bake leggerà la texture vecchia.
> lavoro: 2 2

## In Blender · stessa densità
1. In alto a sinistra nella vista 3D il menu del modo dice **Edit Mode**. Se dice **Object Mode**, passa il mouse sulla centralina e premi **Tab**. Poi, col mouse sulla centralina, premi **A** per selezionare tutto.
2. Passa il mouse sull'editor delle UV, a sinistra, e premi di nuovo **A**: anche le isole sono tutte selezionate.
3. Nell'editor delle UV, menu **UV ▸ Average Islands Scale**.
Le isole cambiano misura: adesso ogni isola ha la stessa densità di tutte le altre.
> lavoro: 3 2

## In Blender · il davanti
Il davanti della centralina è quello che si guarda: dagli più spazio.
1. A destra premi **3** sopra la tastiera, per selezionare le facce. Clicca lo sportello davanti, quello con gli adesivi, e premi **L**: Blender prende tutto il pezzo.
2. Nell'editor delle UV premi **A**, poi **S**, **2** e **Invio**: la sua isola diventa grande il doppio.
3. A destra premi **A**: di nuovo tutto selezionato.
> lavoro: 3 2

## In Blender · Pack Islands
1. Nell'editor delle UV, menu **UV ▸ Pack Islands**. Si apre una finestra con le opzioni.
2. Metti **Margin Method** su **Fraction** e **Margin** a 0.005. Il resto lascialo com'è, e conferma.
3. Controlla: menu **Select ▸ Select Overlap**. Se non si seleziona niente, nessuna isola sta sopra un'altra.
Le isole ora riempiono il quadrato, col margine fra l'una e l'altra.
> lavoro: 3 2

## In Blender · l'immagine nuova
1. Nell'editor delle UV, menu **Image ▸ New**. Chiamala `centralina_1024`, **Width** e **Height** 1024, togli la spunta ad **Alpha**, e premi **OK**.
2. In alto passa al workspace **Shading**. Sotto c'è l'editor dei nodi del materiale.
3. Premi **Shift+A ▸ Texture ▸ Image Texture** e appoggia il nodo nel vuoto. Nel suo menu delle immagini scegli `centralina_1024`. Non collegarlo a niente: è il foglio su cui Blender cuocerà il colore. Lascialo selezionato: deve essere l'ultimo nodo che hai cliccato.
> lavoro: 4 3

## In Blender · il bake
Il **bake** fotografa il colore della centralina com'è adesso e lo ridipinge sull'immagine nuova, seguendo le UV nuove.
1. A destra apri le **Render Properties**, l'icona della macchina fotografica sul retro. Metti **Render Engine** su **Cycles**.
2. Apri il pannello **Bake**. Metti **Bake Type** su **Diffuse**. Sotto, fra i contributi, lascia la spunta solo a **Color**: togli **Direct** e **Indirect**.
3. Più sotto, nel margine, metti **Type** su **Adjacent Faces** e **Size** a 16 px.
4. Premi **Bake**. In pochi secondi l'immagine nuova si riempie.
> lavoro: 4 3

## In Blender · salva ed esporta
1. Nell'editor delle immagini, menu **Image ▸ Save As**. Lascia spenta **Save As Render**, che cambierebbe i colori. Salvala come PNG in `Assets/Samples/RUFA Core/Lezione 09 - Texture/Laboratorio`, col nome `centralina_1024.png`.
2. Nelle **Object Data Properties**, nel pannello **UV Maps**, clicca la mappa vecchia, `UVMap`, e premi **−**: Unity legge solo la prima mappa, e deve essere la nuova. In Blender la centralina ora sembra pasticciata: la texture vecchia legge le UV nuove. In Unity userà la texture nuova.
3. Premi **Tab** per uscire dall'**Edit Mode**. **File ▸ Export ▸ FBX (.fbx)**. Nel riquadro a destra spunta **Selected Objects**, e metti **Apply Scalings** su **FBX Units Scale**.
4. Salva sopra `centralina.fbx`, nella stessa cartella.
> lavoro: 4 3

## In Unity · la centralina nuova
1. Torna in Unity: la centralina e la sua immagine nuova si importano da sole.
2. Seleziona `centralina_1024` nella finestra **Project**: Unity le ha già dato la compressione e le mipmap. Se no, **Compression** su **Normal Quality**, **Generate Mipmap** acceso, **Apply**.
3. Seleziona il materiale `centralina`, in `Materiali`, e trascina `centralina_1024` sul quadratino della **Base Map**.
> verifica: uv-piene Assets/Samples/RUFA Core/Lezione 09 - Texture/Laboratorio/centralina.fbx | 40
> lavoro: 2 1

## La centralina · il dopo
Guarda il **Display 4**: la centralina è uguale a prima, e il davanti tiene tutto il suo dettaglio. Con un sedicesimo della memoria. Fai la foto e scrivi nel file la memoria della texture prima e dopo: la leggi col metro.
> azione: Foto della centralina, dopo | foto-camera | Camera Centralina | Consegne/L09/centralina-dopo.jpg
> verifica: file-esiste Consegne/L09/centralina-dopo.jpg

## Trucchi nel programma 3D
Quello che si fa nel programma 3D, prima che la texture arrivi in Unity:
- **Le trim sheet.** Nei kit di facciate, come quelli della raccolta da cui vengono i modelli del vicolo, cornici, davanzali e stipiti stanno su una texture sola a strisce, che si ripete. Una texture veste tutta la facciata.
- **Le texture che si ripetono**, coi dettagli sopra: l'asfalto è una texture di due metri ripetuta per tutto il vicolo.
- **L'atlas**: più oggetti su una texture sola. Meta: condividi i materiali e usa un atlas quando puoi. L'hai fatto nella lezione 7.
- **I canali impacchettati**: metallo, occlusione e lucidità in una texture sola. Le `_metallo` del vicolo fanno così, e lo stesso file sta in due caselle del materiale: in memoria conta una volta.
- **Le UV specchiate**: le metà uguali di un oggetto possono usare gli stessi pixel. Nella mappa della luce no, l'hai visto nella lezione 8.
- **Niente pixel a quello che non si vede**: il retro contro il muro, il fondo appoggiato a terra.
- **I lati a potenza di due**: 512, 1024, 2048. Le mipmap si dimezzano pulite e i blocchi della compressione entrano giusti.
- **I rilievi nella normal map**: Meta consiglia di pensare a come il dettaglio della geometria apparirà cotto nella normal map.
> lavoro: 2 1

## Trucchi in Unity e sul visore
- La scheda **Android** per le eccezioni: una **Max Size** più piccola o un blocco diverso solo sul visore.
- **Read/Write** sempre spento, se nessuno script legge la texture. Unity stesso ti avvisa quando quelle texture superano i 512 MB.
- Nelle **Project Settings ▸ Quality** c'è il **Global Mipmap Limit**: abbassa tutte le texture di una o più mipmap, per i dispositivi più deboli. Meta vuole che nel progetto resti su **Full Resolution**. I **Mipmap Limit Groups** proteggono le texture importanti.
- Il **Mipmap Streaming** carica solo le mipmap che servono alla camera. Parte con un budget di 512 MB.
- Nei **Build Profiles** le **Asset Import Overrides** abbassano tutte le texture mentre lavori su un progetto grande: le import diventano veloci.
- La UI che non cambia misura non vuole mipmap. Se deve restare nitida, Meta suggerisce anche di non comprimerla.
- Il **Memory Profiler**, il package di Unity, fotografa la memoria e ti mostra ogni texture.
- Sul visore: l'**OVR Metrics Tool**, e `gpumeminfo`, che secondo Meta dice della memoria della scheda video più di `dumpsys meminfo`. Il **Quest Runtime Optimizer** di Meta elenca le texture caricate, dalla più pesante.
- L'APK sullo store di Meta può pesare al massimo 1 GB: le texture compresse servono anche lì.
> lavoro: 2 1

# Da soli · Verifica · Le saracinesche

## Le saracinesche · apri
Tre tratti, tre scene, tre cartelli. Per ogni tratto il giro è quello dell'ingresso:
1. apri la scena, fai le due foto del prima e scrivi il metro nel file;
2. la cura: compressione, normal map e mappe dei dati, **Read/Write**, densità, mipmap;
3. il metro e le due foto del dopo.
La strada l'hai già curata nell'ingresso: le sue texture sono le stesse. Le regole del curatore valgono sempre: non cancellare, non spostare e non sostituire niente. Si cambiano solo le impostazioni delle texture.
Se un compito resta **Da fare** dopo la cura, qualcosa nel tratto è stato spostato o spento: annulla con **Ctrl+Z**, o chiamami. Alla fine di ogni tratto salva con **Ctrl+S**.
> azione: Apri le saracinesche | apri-scena | Lezione 09 - Texture | Saracinesche
> verifica: scena-aperta Saracinesche
> soluzione: Premi il pulsante qui sopra. Oppure, nella finestra **Project**, apri `Assets/Samples/RUFA Core/Lezione 09 - Texture` e fai doppio clic su `Saracinesche`.

## Le saracinesche · vicino, prima
> azione: Foto delle saracinesche da vicino, prima | foto-camera | Camera Vicino | Consegne/L09/saracinesche-vicino-prima.jpg
> verifica: file-esiste Consegne/L09/saracinesche-vicino-prima.jpg
> soluzione: Premi il pulsante della foto. Poi **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)** e scrivi il totale nel file.

## Le saracinesche · lontano, prima
> azione: Foto delle saracinesche da lontano, prima | foto-camera | Camera Lontano | Consegne/L09/saracinesche-lontano-prima.jpg
> verifica: file-esiste Consegne/L09/saracinesche-lontano-prima.jpg
> soluzione: Premi il pulsante della foto.

## Le saracinesche · compresse
> verifica: texture-compresse Oggetti
> soluzione: Seleziona tutte le texture di `Texture/Saracinesche`: **Compression** su **Normal Quality**, **Apply**. Le texture del murale, in `Texture/Murales`, su **High Quality**.

## Le saracinesche · normal map
> verifica: normal-map-giuste Oggetti
> soluzione: Le texture `_nor_gl` di `Texture/Saracinesche`: **Texture Type** su **Normal map**, **Apply**. Le `_metallo`: togli la spunta a **sRGB (Color Texture)**, **Apply**.

## Le saracinesche · densità
Qui ci sono cose di tutte le misure: saracinesche di cinque metri e bombolette di venti centimetri. Il brief è quello dell'ingresso.
> verifica: densita Oggetti | 150 | 2400
> soluzione: Seleziona `Oggetti` e lancia **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**. Per ogni oggetto sopra 2400 abbassa la **Max Size** delle sue texture, una potenza di due alla volta, e misura di nuovo.

## Le saracinesche · mipmap
> verifica: mipmap-accese Oggetti
> soluzione: Tutte le texture di `Texture/Saracinesche` e quella del murale: **Advanced**, spunta a **Generate Mipmap**, **Apply**.

## Le saracinesche · la memoria
> verifica: texture-al-massimo 25 | Oggetti | Strada | Murales
> soluzione: Spegni **Read/Write** su tutte le texture del tratto (**Advanced**). Rilancia il metro e cerca le più pesanti: abbassa la loro **Max Size** finché la densità resta nel brief. Il murale a 2048. Se ancora non ci stai, controlla che le texture della strada siano a 1024.

## Le saracinesche · vicino, dopo
> azione: Foto delle saracinesche da vicino, dopo | foto-camera | Camera Vicino | Consegne/L09/saracinesche-vicino-dopo.jpg
> verifica: file-esiste Consegne/L09/saracinesche-vicino-dopo.jpg
> soluzione: Premi il pulsante della foto. Scrivi il metro nel file e salva con **Ctrl+S**.

## Le saracinesche · lontano, dopo
> azione: Foto delle saracinesche da lontano, dopo | foto-camera | Camera Lontano | Consegne/L09/saracinesche-lontano-dopo.jpg
> verifica: file-esiste Consegne/L09/saracinesche-lontano-dopo.jpg
> soluzione: Premi il pulsante della foto.

# Da soli · Verifica · Il cancello

## Il cancello · apri
In fondo al vicolo c'è il cancello, e prima del cancello una rete metallica. La rete è una texture coi buchi: dove l'alfa è trasparente, la scheda video non disegna niente. Le mipmap la fanno sparire da lontano, se non la curi bene.
E c'è l'auto sotto il telo: lo studio, per risparmiare, ha rimpicciolito lei. Proprio la cosa più grande del vicolo.
> azione: Apri il cancello | apri-scena | Lezione 09 - Texture | Cancello
> verifica: scena-aperta Cancello
> soluzione: Premi il pulsante qui sopra. Oppure, nella finestra **Project**, apri `Assets/Samples/RUFA Core/Lezione 09 - Texture` e fai doppio clic su `Cancello`.

## Il cancello · vicino, prima
> azione: Foto del cancello da vicino, prima | foto-camera | Camera Vicino | Consegne/L09/cancello-vicino-prima.jpg
> verifica: file-esiste Consegne/L09/cancello-vicino-prima.jpg
> soluzione: Premi il pulsante della foto. Poi il metro, e il totale nel file.

## Il cancello · lontano, prima
> azione: Foto del cancello da lontano, prima | foto-camera | Camera Lontano | Consegne/L09/cancello-lontano-prima.jpg
> verifica: file-esiste Consegne/L09/cancello-lontano-prima.jpg
> soluzione: Premi il pulsante della foto.

## Il cancello · compresse
> verifica: texture-compresse Oggetti
> soluzione: Tutte le texture di `Texture/Cancello`: **Compression** su **Normal Quality**, **Apply**. Il murale su **High Quality**.

## Il cancello · normal map
> verifica: normal-map-giuste Oggetti
> soluzione: Le texture `_nor_gl` di `Texture/Cancello`: **Texture Type** su **Normal map**, **Apply**. Le `_metallo`: togli la spunta a **sRGB (Color Texture)**, **Apply**.

## Il cancello · mipmap
Accendi le mipmap e guarda la rete sul **Display 3**: da lontano si assottiglia, quasi sparisce. Perché le copie piccole mescolano i pixel pieni coi buchi, e la trasparenza cresce.
> verifica: mipmap-accese Oggetti
> soluzione: Tutte le texture di `Texture/Cancello` e quella del murale: **Advanced**, spunta a **Generate Mipmap**, **Apply**.

## Il cancello · la rete
Per una texture coi buchi Unity ha una spunta apposta: **Preserve Coverage** tiene la stessa parte di pieni in ogni mipmap. Meta ricorda anche che le texture coi buchi costano: usale solo dove servono.
> verifica: copertura Oggetti
> soluzione: Seleziona la texture colore della rete, quella in PNG di `Texture/Cancello`. Sotto **Generate Mipmap** spunta **Preserve Coverage** (se non la vedi, apri **Generation Settings**), con **Alpha Cutoff** a 0.5, e premi **Apply**.

## Il cancello · l'auto
> verifica: densita Oggetti | 150 | 2400
> soluzione: Seleziona `Oggetti` e lancia **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**. L'auto è sotto 150: alza la **Max Size** delle sue texture a 2048. Le altre cose sopra 2400 scendono.

## Il cancello · la memoria
> verifica: texture-al-massimo 35 | Oggetti | Strada | Murales
> soluzione: Spegni **Read/Write** su tutte le texture del tratto. Rilancia il metro e abbassa la **Max Size** delle più pesanti, finché la densità resta nel brief. Il murale a 2048. Se ancora non ci stai, controlla che le texture della strada siano a 1024.

## Il cancello · vicino, dopo
> azione: Foto del cancello da vicino, dopo | foto-camera | Camera Vicino | Consegne/L09/cancello-vicino-dopo.jpg
> verifica: file-esiste Consegne/L09/cancello-vicino-dopo.jpg
> soluzione: Premi il pulsante della foto. Scrivi il metro nel file e salva con **Ctrl+S**.

## Il cancello · lontano, dopo
> azione: Foto del cancello da lontano, dopo | foto-camera | Camera Lontano | Consegne/L09/cancello-lontano-dopo.jpg
> verifica: file-esiste Consegne/L09/cancello-lontano-dopo.jpg
> soluzione: Premi il pulsante della foto.

# Da soli · Verifica · La scala antincendio

## La scala · apri
Qui si guarda in alto: la scala antincendio, le grondaie, i tubi, la facciata. Niente è a portata di mano, quasi tutto è lontano. Il brief cambia: **da 60 a 600 pixel per metro**, perché da due metri il visore ne mostra circa 570.
Per le cose lontane va bene anche il blocco più grande: **Low Quality**, ASTC 8 × 8.
> azione: Apri la scala | apri-scena | Lezione 09 - Texture | Scala
> verifica: scena-aperta Scala
> soluzione: Premi il pulsante qui sopra. Oppure, nella finestra **Project**, apri `Assets/Samples/RUFA Core/Lezione 09 - Texture` e fai doppio clic su `Scala`.

## La scala · vicino, prima
> azione: Foto della scala da vicino, prima | foto-camera | Camera Vicino | Consegne/L09/scala-vicino-prima.jpg
> verifica: file-esiste Consegne/L09/scala-vicino-prima.jpg
> soluzione: Premi il pulsante della foto. Poi il metro, e il totale nel file.

## La scala · lontano, prima
> azione: Foto della scala da lontano, prima | foto-camera | Camera Lontano | Consegne/L09/scala-lontano-prima.jpg
> verifica: file-esiste Consegne/L09/scala-lontano-prima.jpg
> soluzione: Premi il pulsante della foto.

## La scala · compresse
> verifica: texture-compresse Oggetti
> soluzione: Tutte le texture di `Texture/Scala`: **Compression** su **Low Quality**, **Apply**. Il murale su **High Quality**.

## La scala · normal map
> verifica: normal-map-giuste Oggetti
> soluzione: Le texture `_nor_gl` di `Texture/Scala`: **Texture Type** su **Normal map**, **Apply**. Le `_metallo`: togli la spunta a **sRGB (Color Texture)**, **Apply**.

## La scala · mipmap
> verifica: mipmap-accese Oggetti
> soluzione: Tutte le texture di `Texture/Scala` e quella del murale: **Advanced**, spunta a **Generate Mipmap**, **Apply**.

## La scala · densità
> verifica: densita Oggetti | 60 | 600
> soluzione: Seleziona `Oggetti` e lancia **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**. Abbassa la **Max Size** di ogni texture sopra 600, una potenza di due alla volta: per le cose lontane basta poco, spesso 512.

## La scala · la memoria
> verifica: texture-al-massimo 15 | Oggetti | Strada | Murales
> soluzione: Spegni **Read/Write** su tutte le texture del tratto. Rilancia il metro e abbassa la **Max Size** delle più pesanti, finché la densità resta nel brief. Il murale a 2048. Se ancora non ci stai, controlla che le texture della strada siano a 1024.

## La scala · vicino, dopo
> azione: Foto della scala da vicino, dopo | foto-camera | Camera Vicino | Consegne/L09/scala-vicino-dopo.jpg
> verifica: file-esiste Consegne/L09/scala-vicino-dopo.jpg
> soluzione: Premi il pulsante della foto. Scrivi il metro nel file e salva con **Ctrl+S**.

## La scala · lontano, dopo
> azione: Foto della scala da lontano, dopo | foto-camera | Camera Lontano | Consegne/L09/scala-lontano-dopo.jpg
> verifica: file-esiste Consegne/L09/scala-lontano-dopo.jpg
> soluzione: Premi il pulsante della foto.

## Il curatore
Per ogni tratto, il tuo compagno di banco guarda le foto da vicino senza sapere qual è la curata, e prova a indovinare. Poi quelle da lontano. Scrivi nel file cosa ha risposto, tratto per tratto.
> lavoro: 4 3

# Da soli · Il tuo progetto

## La tua scena
Ora le texture del tuo progetto. Apri la scena del tuo progetto.
> azione: Apri la tua scena | apri-scena-progetto | Progetto
> verifica: scena-aperta Progetto

## Il prima
Lancia il metro sulla tua scena e scrivi il totale nel file. Poi la foto dalla `Camera foto`.
> azione: Foto del progetto, prima | foto-camera | Camera foto | Consegne/L09/progetto-prima.jpg
> verifica: file-esiste Consegne/L09/progetto-prima.jpg

## La cura
Texture per texture, dalla più pesante della tabella:
- la **Max Size** giusta per la sua densità, misurata col metro della densità;
- **Compression** su **Normal Quality**, **High Quality** per quello che si guarda da vicino, **Low Quality** per quello che sta lontano;
- **Generate Mipmap** acceso, tranne la UI;
- **Normal map** per le normal map, **sRGB** spento per le mappe dei dati;
- **Read/Write** spento.
Per le texture che non contano c'è una scorciatoia: selezionale e usa **RUFA ▸ Strumenti ▸ Texture: preset mobile 1024 (selezione)**. Quelle che contano le curi a mano.
> lavoro: 15 10

## Il dopo
Il metro di nuovo, il totale nel file, e la foto del dopo. Chi vuole fa la build per il visore e guarda quanto pesa l'APK prima e dopo.
> azione: Foto del progetto, dopo | foto-camera | Camera foto | Consegne/L09/progetto-dopo.jpg
> verifica: file-esiste Consegne/L09/progetto-dopo.jpg

## Le misure
Completa il file delle misure: ogni segnaposto tra « » diventa un numero o una frase. Per ogni texture che hai tenuto a 2048 o più, scrivi perché.
> verifica: file-compilato Consegne/L09/misure.md | «da scrivere»

## A fine lezione
Salva il lavoro nel tuo repository. Chiudi Unity e, nella cartella della tua copia, lancia:
`git salva "Lezione 09"`
> lavoro: 1 1
