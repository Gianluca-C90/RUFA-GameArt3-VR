# Lezione 9 — Le texture nel vicolo dei murales: la guida

Questa è la guida da tenere aperta mentre lavori. Ci ho messo le stesse procedure del tutorial, tutte in un posto solo e in ordine, il laboratorio di Blender passo per passo e i trucchi del mestiere. E ci ho messo tutte le regole che Meta e Unity danno sulle texture e sulla memoria del visore. Ogni regola ha il suo link, e in fondo trovi l'elenco completo delle fonti.

## 1. Il cliente e il budget
Oggi lavori per un festival di street art. Il festival ha fatto dipingere i murales in un vicolo della città, e lo vuole sul Quest 3S: chi non può venire lo percorre col visore e guarda i murales da vicino. I modelli vengono da Poly Haven, dalla raccolta «Hidden Alley». Sono modelli CC0, cioè liberi: si possono usare e cambiare senza chiedere il permesso. I murales sono quadri famosi, di pubblico dominio, ridipinti sui muri come omaggio ai maestri. Le foto dei quadri vengono dal Metropolitan Museum of Art di New York.

Il problema di oggi sono le **texture**: le immagini che danno il colore e i dettagli alla superficie dei modelli.

**Tutto al massimo.** Il festival ha passato il vicolo a uno studio che fa render per il cinema. Lì hanno importato tutte le texture «al massimo, per stare sicuri»: la dimensione massima, **Max Size**, a 8192 pixel; nessuna compressione; niente mipmap, «perché sfocano»; e **Read/Write** acceso. Le normal map le hanno importate come immagini qualunque, e le mappe del metallo e della lucidità come se fossero colori. E la densità è a caso: il topo ha una texture grande come quella di un murale, mentre l'auto sotto il telo è sfocata. Sul PC va. Sul visore no. Tutte queste parole te le spiego nelle sezioni dalla 4 alla 7.

Unity di serie fa già quasi tutto giusto. Lo vedi col tuo murale, nella sezione 2: il guaio è chi mette tutto al massimo.

**La memoria del visore.** Sul Quest la memoria è una sola: la usano il sistema, la tua app e la scheda video, cioè la GPU. Meta lo scrive così: tutte le misure della memoria dell'app comprendono anche quella della scheda video ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)). Il Quest 3S ha 8 GB di memoria ([Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/)), e non sono tutti per te: il sistema tiene la sua parte. Un'app può usarne al massimo 5,75 GiB. Oltre, il sistema la chiude con un «Low Memory Kill», e il giocatore si ritrova fuori dal gioco ([Meta, la memoria](https://developers.meta.com/horizon/essentials/memory-ram/)).

Due parole di quella pagina. Il **GiB** è il GB contato a potenze di due: 1024 × 1024 × 1024 byte. E Meta misura la memoria dell'app come **PSS**: è il modo in cui Android conta la memoria di un'app, cioè tutta quella che usa da sola, più una parte di quella che divide con gli altri programmi. Le texture stanno in quei 5,75 GiB insieme a tutto il resto: ogni MB di texture è un MB in meno per il resto del gioco.

**Il budget del cliente.** All'imbocco di ogni tratto del vicolo il cliente ha messo un cartello col budget: quanti MB di texture può usare quel tratto sul visore.
- L'ingresso: 50 MB.
- Le saracinesche: 25 MB.
- Il cancello: 35 MB.
- La scala antincendio: 15 MB.

Il budget conta tutto: anche **Read/Write**. Con quella spunta ancora accesa, anche la cura giusta pesa il doppio, e non ci sta. Il cliente ha scritto anche un **brief**, cioè le istruzioni per il lavoro, sulla densità delle texture. Lo trovi nella sezione 6.

**Le regole di Meta.**
- [Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/): comprimi le texture. Una sola texture 4K occupa 67 MB, senza contare le mipmap. Tieni le texture solo nella memoria della scheda video: una copia in più raddoppia la memoria che occupano.
- [Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/): su un visore, una texture più grande di 2048 × 2048 ha una risoluzione eccessiva.
- [Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/): preferisci i formati compressi ASTC, e usa l'ASTC come impostazione di tutto il progetto. Usa sempre le mipmap per le texture del gioco: Meta lo mette fra i modi per ridurre la banda della memoria.
- [Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/): il filtro trilineare di solito è una buona idea in VR; costa, ma ne vale la pena. Il filtro anisotropico si può usare, ma con un solo campionamento anisotropico per pixel.
- [Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/): le texture dell'Asset Store arrivano spesso a risoluzioni sprecate per un visore autonomo, e spesso le puoi rimpicciolire senza una differenza che si veda. L'alpha test, il trucco delle texture coi buchi, costa molto. Condividi i materiali e usa un atlas quando puoi. Cuoci nelle texture più dettagli che puoi.
- [Meta, i consigli di Arm](https://developers.meta.com/horizon/blog/top-tips-from-arm-for-vr-asset-optimization/): per l'ASTC parti dai blocchi 5 × 5 o 6 × 6, e passa a blocchi più grandi per le cose che occupano poco del campo visivo. Le mipmap tolgono l'aspetto sgranato dell'aliasing.
- [Meta, gli errori di rendering comuni](https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/): se una texture sta sempre alla stessa distanza, puoi sceglierle la risoluzione perfetta. In VR non succede quasi mai.
- [Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/): il Quest 3S mostra 1832 × 1920 pixel per occhio, 20 pixel per grado.
- [Meta, pubblicare l'APK](https://developers.meta.com/horizon/resources/publish-apk/): l'APK, il file dell'app per il visore, può pesare al massimo 1 GB.

**Le regole di Unity.**
- [Unity, ridurre il lavoro di CPU e GPU](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/optimizing-graphics-performance): la scheda video legge le texture compresse così come sono, e così usano solo una parte della banda.
- [Unity, le impostazioni per piattaforma](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/class-texture-importer/type-specific): su Android il formato di serie è l'ASTC. **Compression** su **Normal Quality** dà l'ASTC 6 × 6, **High Quality** il 4 × 4, **Low Quality** l'8 × 8. Sul PC Unity usa il DXT1 o il DXT5, e il BC7 con **High Quality**.
- [Unity, i formati delle texture](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/texture-formats-reference): quanti bit per pixel occupa ogni formato. La tabella è nella sezione 5.
- [Unity, i fondamenti della compressione](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/fundamentals): scegli il formato con meno bit per pixel che ti dà ancora la qualità che vuoi. Il Crunch non cambia la memoria mentre il gioco gira.
- [Unity, le mipmap](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-mipmaps-introduction): le mipmap rendono il disegno più veloce e tolgono gli artefatti. Pesano il 33% in più, sul disco e in memoria. Non servono a una UI che non cambia misura.
- [Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default): **Read/Write** tiene una copia della texture per gli script e raddoppia la memoria: accendilo solo se uno script la legge. **sRGB (Color Texture)** va acceso per le texture di colore, e spento per quelle che tengono numeri che ti servono esatti. **Preserve Coverage** tiene le texture coi buchi nelle mipmap. **Aniso Level** aiuta le texture viste di sbieco, come i pavimenti e il terreno, ma costa.
- [Unity, la configurazione del progetto e gli asset](https://unity.com/how-to/project-configuration-and-assets): usa le impostazioni più basse che danno ancora un risultato accettabile.

Quanti MB di texture può avere una scena sul Quest? Né Meta né Unity danno un numero. Ne parliamo nella sezione 12.

## 2. Il vicolo
**I modelli nuovi.** La prima pagina del tutorial controlla che nel progetto ci siano i modelli del vicolo, in `Assets/Demo/Models/Vicolo`. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file. Unity Hub deve essere aperto, perché il progetto riscarica i suoi package.

**Il rig del PC.** Oggi il visore resta spento. Dal menu **RUFA ▸ Play mode**, se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce. In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.

**L'editor sul PC.** Se l'ultima volta hai fatto una build per il visore, l'editor è rimasto su Android: riportalo al PC. Dal menu **File ▸ Build Profiles**, a sinistra scegli **Windows** e premi **Switch Platform**. Unity ci mette qualche minuto. Fallo prima di aprire il vicolo: quando cambi piattaforma, Unity può dover reimportare tutte le texture, e quelle del vicolo sono tante e grandi. Perché il PC? L'Inspector ti dà il peso di una texture per la piattaforma attiva, e le foto le fa il PC. Il metro della sezione 3, invece, conta sempre per il visore.

**Apri il vicolo.** Il pulsante **Apri il vicolo** del tutorial copia il vicolo nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 09 - Texture`, e apre l'ingresso. Ci mette un po': le texture sono tante e grandi, e questo è già un indizio. La copia è tua: puoi cambiarla quanto vuoi, e `git aggiorna` non la tocca. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.

Il vicolo ha quattro tratti, e ogni tratto è una scena: `Ingresso`, `Saracinesche`, `Cancello` e `Scala`. Un gioco fa lo stesso: carica un pezzo alla volta, e la memoria che conta è quella del pezzo caricato. Per questo ogni budget vale per la sua scena.

**I tratti.**
- **L'ingresso**, che curiamo insieme e dove fai il laboratorio. L'asfalto, i muri intonacati e di mattoni, il marciapiede. Due murales: «La grande onda» di Hokusai e il «Campo di grano con cipressi» di Van Gogh. Il lampione, l'idrante, il cassonetto, il topo, il tombino, la telecamera e la saracinesca di un negozio. Sul muro a sinistra, in fondo, il muro libero per il tuo murale. In fondo c'è anche la centralina elettrica del laboratorio.
- **Le saracinesche.** Due saracinesche, una seconda centralina, lo stereo, una gomma, un cerchione e le bombolette, e sul muro un murale: la «Parata del circo» di Seurat. Cose di tutte le misure.
- **Il cancello.** In fondo il cancello di ferro, e prima del cancello la rete metallica. Il portone, la barriera di cemento, l'auto sotto il telo. Oltre la rete, sul muro, un murale: gli «Iris» di Van Gogh, che si guardano attraverso la rete.
- **La scala antincendio.** La scala, la grondaia, il tubo dell'aria, la lampada di sicurezza, una lanterna, e in alto sulla facciata un murale: il ritratto di Mäda Primavesi di Klimt. Quasi tutto è lontano.

**Come sono fatti.** In ogni scena le cose stanno in poche radici, gli oggetti in cima alla Hierarchy:
- `Strada`: l'asfalto, i muri e il marciapiede, con le stesse texture nei quattro tratti;
- `Oggetti`: le cose del tratto;
- `Murales`: i murales del tratto;
- nell'ingresso, `Laboratorio`: la centralina del laboratorio;
- nell'ingresso, `Il tuo murale`: il muro libero.

Nella cartella del vicolo le texture stanno in `Texture`, divise in cartelle: `Strada`, `Murales`, e una per ogni tratto, cioè `Ingresso`, `Saracinesche`, `Cancello` e `Scala`. Il nome di ogni file dice cos'è:
- `_diff` è il colore. Se è un PNG, nell'alfa tiene i buchi: succede con la rete metallica e con le casse dello stereo.
- `_nor_gl` è la normal map. «gl» sta per OpenGL: è la versione della normal map che usa Unity.
- `_metallo` tiene tre mappe in una: il metallo nel rosso, l'occlusione nel verde e la lucidità nell'alfa. L'**occlusione** è il buio negli incavi.

I materiali stanno nella cartella `Materiali`, la centralina in `Laboratorio`. I modelli stanno in `Assets/Demo/Models/Vicolo`, e non li tocchi.

**Le camere.** Ogni tratto ha due camere fisse. `Camera Vicino`, sul **Display 2**, guarda da vicino la cosa che conta: il murale nell'ingresso e nelle saracinesche, l'auto nel cancello, la scala nella scala antincendio. `Camera Lontano`, sul **Display 3**, guarda giù per il vicolo. Nell'ingresso c'è anche `Camera Centralina`, sul **Display 4**: la centralina da vicino, per il laboratorio. Le camere hanno il tag `EditorOnly`: nell'app per il visore non ci sono.
1. Clicca la linguetta **Game**.
2. In alto a sinistra nella Game view apri il menu **Display 1** e scegli **Display 2**. Il **Display 1** è il tuo rig, in Play.
3. Accanto c'è il menu delle proporzioni: scegli **16:9 Aspect**. Così l'inquadratura è la stessa su tutti i PC.

**Il cartello.** All'imbocco di ogni tratto c'è il cartello del cliente: il nome del tratto e il budget, in MB di texture sul visore.

**Il tuo murale.** Nell'ingresso, sul muro a sinistra in fondo, il festival ha lasciato un muro libero. È per te: se hai un tuo disegno, una tua grafica o una tua foto, mettila lì.
1. Trascina il file PNG o JPG dall'Esplora file alla cartella `Assets/Progetto`, nella finestra **Project**.
2. Nella Hierarchy apri `Il tuo murale` e seleziona `Muro libero`.
3. In fondo all'Inspector apri il materiale `Il tuo murale` con la freccia. Trascina la tua immagine sul quadratino accanto a **Base Map**.

Poi seleziona la tua immagine nella finestra **Project** e guarda l'Inspector. Unity l'ha importata da solo con **Max Size** 2048, la compressione e le mipmap. Di serie fa già quasi tutto giusto. Il tuo murale conta nel budget dell'ingresso, come quelli veri.

**Il file delle misure.** Il pulsante del tutorial crea `Consegne/L09/misure.md` e lo apre nel blocco note. Tienilo aperto: ci scrivi i numeri di ogni tratto, prima e dopo. Com'è fatto lo trovi nella sezione 11.

## 3. Come si misura
**Il peso nell'Inspector.** Seleziona una texture nella finestra **Project**. In fondo all'Inspector c'è l'anteprima, e sotto l'anteprima Unity scrive le dimensioni, il formato e il peso. È il peso per la piattaforma attiva, cioè il PC. Finché la texture non è compressa, sul visore pesa lo stesso. Dopo la cura no: il PC e il visore usano formati diversi.

**Il metro della memoria.** Per sapere quanto pesano sul visore tutte le texture della scena aperta:
1. Dal menu in alto apri **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)**.
2. Nella **Console** compare una tabella: una riga per texture, dalla più pesante. Ogni riga dice il nome, la dimensione e il formato sul visore, se ha le mipmap e quanti MB pesa. In fondo c'è il totale.
3. Confronta il totale col budget del cartello, e scrivilo nel file delle misure.

Il metro conta le texture dei materiali di tutti gli oggetti della scena aperta, e ognuna una volta sola, anche se la usano due materiali. Le conta come le tiene il visore: col formato e la dimensione che Unity usa su Android, con tutte le mipmap, e il doppio se c'è **Read/Write**. Funziona anche con l'editor sul PC.

**Il metro della densità.** Per sapere quanti pixel per metro ha ogni oggetto:
1. Nella Hierarchy seleziona una radice, per esempio `Oggetti`.
2. Dal menu in alto apri **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**.
3. Nella **Console** compare ogni oggetto con la densità della sua **Base Map** sul visore, in pixel per metro. Se un oggetto ha più parti, i numeri sono più di uno.

**L'audit.** **RUFA ▸ Strumenti ▸ Texture: audit (selezione)** fa lo stesso conto del metro, ma sulle texture o sulle cartelle che selezioni nella finestra **Project**. Ti serve nel tuo progetto.

**Il conto a mano.** È il modo più veloce per capire quanto pesa una texture. Lo trovi nella sezione 4.

**Sul visore.** I numeri veri del Quest li leggi sul visore, con gli strumenti della sezione 9.

## 4. Quanto pesa una texture
**Il file e la memoria.** Una texture sul disco è un file JPG o PNG, compresso per occupare poco. La scheda video però non sa leggere un JPG. Unity lo trasforma in un formato che la scheda video legge così com'è, e quel formato occupa memoria mentre il gioco gira. Senza compressione ogni pixel occupa un byte per colore: 3 byte per il rosso, il verde e il blu; 4 se c'è anche l'alfa, il canale della trasparenza. Un file da pochi MB sul disco diventa decine di MB in memoria.

**Il conto a mano.** La texture del topo è 4096 × 4096 pixel, un JPG senza alfa:

4096 × 4096 × 3 byte = 50.331.648 byte, cioè **48 MB**.

Unity conta il MB come 1024 × 1024 byte. Con l'alfa sarebbero 4 byte per pixel, cioè 64 MB. Meta scrive proprio così: una sola texture 4K occupa 67 MB, senza contare le mipmap ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)). I conti tornano: Meta conta il MB come un milione di byte. Il topo è lungo quindici centimetri, e ha una texture grande come quella di un murale. Scrivi il conto nel file delle misure.

**Read/Write.** Lo studio ha acceso anche **Read/Write** su tutte le texture, «per sicurezza». Con quella spunta Unity tiene una seconda copia della texture, che uno script può leggere e cambiare. Unity lo scrive: la copia raddoppia la memoria, e per questo di serie la spunta è spenta ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Meta dice lo stesso: tieni le texture solo nella memoria della scheda video, perché una copia in più raddoppia la memoria ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)). Nel vicolo nessuno script legge le texture. Il topo, con **Read/Write**, pesa 96 MB.

**I limiti di Meta.** Su un visore una texture più grande di 2048 × 2048 ha già una risoluzione eccessiva ([Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/)). E le texture dell'Asset Store, il negozio di Unity, arrivano spesso a risoluzioni sprecate per un visore autonomo: spesso le puoi rimpicciolire senza una differenza che si veda ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)). Lo stesso vale per quelle che scarichi da altri siti.

**Il topo nell'Inspector.**
1. Nella finestra **Project** apri `Assets/Samples/RUFA Core/Lezione 09 - Texture/Texture/Ingresso` e seleziona `street_rat_diff`, il colore del topo.
2. In fondo all'Inspector, sotto l'anteprima, leggi le dimensioni, il formato e il peso.

Il formato è **RGB24**: nessuna compressione, 3 byte per pixel.

**Il metro, prima.** Lancia **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)**. Scrivi il totale nel file delle misure, accanto a «prima», e confrontalo col cartello: l'ingresso ha 50 MB.

**Le foto del prima.** Due foto, una per pagina del tutorial: il murale da vicino, con `Camera Vicino`, e il vicolo da lontano, con `Camera Lontano`. Finiscono in `Consegne/L09`, accanto al file delle misure: `ingresso-vicino-prima.jpg` e `ingresso-lontano-prima.jpg`. Alla fine le confronterai con quelle del dopo.

## 5. Comprimere
**I blocchi.** La scheda video ha i suoi formati compressi. Dividono la texture in **blocchi** di pixel, per esempio 6 × 6, e scrivono ogni blocco in pochi byte. La scheda video li legge così come sono, senza decomprimerli. Unity aggiunge un vantaggio: una texture compressa usa solo una parte della **banda**, cioè dei dati che la scheda video legge dalla memoria a ogni frame ([Unity, ridurre il lavoro di CPU e GPU](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/optimizing-graphics-performance)).

**L'ASTC.** Sul Quest il formato è l'**ASTC**. Meta lo scrive chiaro: preferisci i formati ASTC, e usa l'ASTC come impostazione di tutto il progetto ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)). Nel nostro progetto è già così: su Android l'ASTC è il formato di serie di Unity ([Unity, le impostazioni per piattaforma](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/class-texture-importer/type-specific)). Ogni blocco ASTC occupa 16 byte, qualunque sia la sua misura:
- 4 × 4: 1 byte per pixel, la qualità più alta;
- 6 × 6: meno di mezzo byte per pixel, la via di mezzo;
- 8 × 8: un quarto di byte per pixel, per le cose lontane.

**I bit per pixel.** Unity misura i formati in bit per pixel. Il **bit** è la cifra più piccola della memoria: 8 bit fanno un byte. Ecco i numeri di Unity ([Unity, i formati delle texture](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/texture-formats-reference)):

| Formato | Bit per pixel |
|---|---|
| RGBA32, senza compressione | 32 |
| ASTC 4 × 4 | 8 |
| ASTC 5 × 5 | 5,12 |
| ASTC 6 × 6 | 3,56 |
| ASTC 8 × 8 | 2 |
| DXT1, sul PC | 4 |
| BC7, sul PC | 8 |

L'RGB24 del topo ne usa 24: tre byte da 8 bit. Quindi il topo in ASTC 6 × 6 pesa circa un settimo di prima. La regola di Unity: scegli il formato con meno bit per pixel che ti dà ancora la qualità che vuoi ([Unity, i fondamenti della compressione](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/fundamentals)).

**Le tre qualità.** Il blocco non lo scegli a mano. Nell'Inspector di una texture, nella scheda **Default**, c'è **Compression** ([Unity, le impostazioni per piattaforma](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/class-texture-importer/type-specific)):
- **Normal Quality**: sul visore ASTC 6 × 6; sul PC DXT1, o DXT5 se la texture ha l'alfa;
- **High Quality**: sul visore ASTC 4 × 4, sul PC BC7;
- **Low Quality**: sul visore ASTC 8 × 8.

**La scheda Android.** La scheda col robottino, **Android**, serve per le eccezioni. Con la spunta **Override For Android** scegli un formato preciso, o una **Max Size** diversa, solo per il visore. Il consiglio che Arm dà sul blog di Meta: parti da 5 × 5 o 6 × 6, e passa a blocchi più grandi per le cose che occupano poco del campo visivo ([Meta, i consigli di Arm](https://developers.meta.com/horizon/blog/top-tips-from-arm-for-vr-asset-optimization/)).

**Il Crunch.** Fra le opzioni della scheda **Default** c'è anche **Use Crunch Compression**, una compressione in più per il file. Oggi non serve: Unity scrive che non cambia la memoria mentre il gioco gira ([Unity, i fondamenti della compressione](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/fundamentals)).

**La cura · la strada.** Le texture della strada sono le stesse in tutti e quattro i tratti: le curi una volta sola, qui.
1. Nella finestra **Project** apri `Texture/Strada`, nella cartella del vicolo.
2. Clicca la prima texture, poi **Shift**+clic sull'ultima: sono tutte selezionate, e l'Inspector le cambia insieme.
3. Nella scheda **Default** metti **Compression** su **Normal Quality**.
4. Premi **Apply**, in fondo. Unity ci mette qualche secondo per texture.

**La cura · gli oggetti.** Fai lo stesso con tutte le texture di `Texture/Ingresso`: **Compression** su **Normal Quality**, poi **Apply**. Comprimi anche la texture della centralina, in `Laboratorio`: la sua cura vera arriva nel laboratorio.

**La cura · i murales.** I murales sono quello che il visitatore guarda da vicino: per loro la qualità più alta. Seleziona le texture di `Texture/Murales`, metti **Compression** su **High Quality** e premi **Apply**. Sul visore diventano ASTC 4 × 4.

**Le normal map.** Una **normal map** è la texture che finge i rilievi: i mattoni, le saldature, le ammaccature. Non contiene colori ma direzioni, e Unity deve sapere che è una normal map. Lo studio l'ha importata come un'immagine qualunque.
1. Seleziona le texture che finiscono con `_nor_gl`, in `Texture/Strada` e in `Texture/Ingresso`.
2. In cima all'Inspector metti **Texture Type** su **Normal map** e premi **Apply**.

Anche il materiale te lo segnala: sotto la casella **Normal Map** compare il pulsante **Fix Now**. Premerlo fa lo stesso: Unity cambia il tipo della texture e la reimporta.

**Le mappe dei dati.** Le texture che finiscono con `_metallo` dicono quanto la superficie è di metallo, quanto è lucida e dove è in ombra negli incavi: sono dati, non colori. **sRGB (Color Texture)** dice a Unity che la texture è un colore, salvato come si salvano le foto: prima dei calcoli della luce, Unity lo converte. Unity: accendilo per le texture di colore, spegnilo per quelle che tengono numeri che ti servono esatti ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Su una mappa dei dati, quella conversione cambierebbe i numeri.
1. Seleziona le texture che finiscono con `_metallo`, in `Texture/Ingresso`.
2. Togli la spunta a **sRGB (Color Texture)** e premi **Apply**.

**Spegni Read/Write.**
1. Seleziona le texture di `Texture/Strada`, `Texture/Ingresso`, `Texture/Murales` e la centralina. Puoi farlo una cartella alla volta.
2. Apri la tendina **Advanced**, togli la spunta a **Read/Write** e premi **Apply**.

## 6. Le dimensioni giuste
**La densità.** La **densità** è quanti pixel di texture stanno su un metro di superficie. Poly Haven la scrive per ogni modello che pubblica. Con le texture a 8K, cioè 8192 pixel per lato, il topo ha 69.523 pixel per metro. L'auto sotto il telo, nel cancello, ne ha 1.302: cinquanta volte meno. È la densità **incoerente**: il topo, che quasi nessuno guarda, è nitidissimo; l'auto, la cosa più grande del vicolo, sarebbe la più sfocata.

**Quanti pixel vede il visore.** Il Quest 3S mostra 1832 × 1920 pixel per occhio, e Meta dà la sua nitidezza: **20 pixel per grado** ([Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/)). Un metro di superficie, visto da un metro di distanza, occupa circa 57 gradi del tuo campo visivo: il visore gli dedica circa 1150 pixel. Da due metri la metà. Da mezzo metro il doppio, circa 2300.

Una texture più fitta di quello che il visore mostra dal punto più vicino a cui arrivi è memoria buttata: quei pixel non li vede nessuno. Meta: se una cosa sta sempre alla stessa distanza, puoi sceglierle la risoluzione perfetta; in VR non succede quasi mai ([Meta, gli errori di rendering comuni](https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/)). Per questo si conta dal punto più vicino. E Unity: usa le impostazioni più basse che danno ancora un risultato accettabile ([Unity, la configurazione del progetto e gli asset](https://unity.com/how-to/project-configuration-and-assets)).

**Il brief del festival.**
- Gli oggetti dell'ingresso, delle saracinesche e del cancello: **da 150 a 2400 pixel per metro**. Ti puoi chinare fino a mezzo metro, e da lì il visore ne mostra circa 2300.
- I murales: **da 250 a 1200 pixel per metro**. Si guardano da un metro o due, e devono restare nitidi. E Meta ti ricorda che sul visore oltre 2048 è troppo.
- Gli oggetti della scala antincendio: **da 60 a 600 pixel per metro**. Lì tutto è lontano: da due metri il visore ne mostra circa 570.

**La cura · il topo scende.**
1. Nella Hierarchy seleziona `Oggetti` e lancia **RUFA ▸ Strumenti ▸ Texture: densità (selezione)**.
2. Per ogni oggetto fuori dal brief cambia la **Max Size** delle sue texture, nella scheda **Default**, e premi **Apply**.
3. Misura di nuovo.

Comincia dal topo: scendi di potenza di due in potenza di due, 2048, 1024, 512, 256, finché la sua densità non entra nel brief. Se dimezzi la **Max Size**, dimezzi la densità. Fai lo stesso con le altre texture troppo fitte. La normal map di un oggetto può stare alla stessa misura del suo colore.

Curare non vuol dire solo rimpicciolire: un oggetto troppo rado si alza. Lo vedrai nel cancello.

**La cura · la strada a 1024.** Le texture della strada si ripetono: l'asfalto ogni due metri, l'intonaco e i mattoni ogni metro e mezzo. A 1024 l'asfalto ha già 512 pixel per metro, dentro il brief. E la strada sta in tutti e quattro i tratti: pesa su tutti e quattro i budget. Seleziona le texture di `Texture/Strada`, metti la **Max Size** a 1024 e premi **Apply**.

**La cura · i murales nitidi.** Seleziona `Murales`, misura la densità, e metti la **Max Size** delle texture di `Texture/Murales` a 2048.

## 7. Le mipmap
**Cosa sono.** Le **mipmap** sono copie della texture sempre più piccole: metà, un quarto, un ottavo, fino a un pixel. Quando una cosa è lontana, la scheda video legge la copia della sua misura invece dell'originale. Senza mipmap, da lontano la scheda video salta i pixel a caso: la texture tremola e fa righe strane. Questo difetto si chiama **aliasing**.

Le regole:
- [Unity, le mipmap](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-mipmaps-introduction): rendono il disegno più veloce e tolgono gli artefatti, cioè i difetti come il tremolio. Pesano il 33% in più, sul disco e in memoria. Non servono a una UI che non cambia misura.
- [Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/): usa sempre le mipmap per le texture del gioco. Meta lo scrive fra i modi per ridurre la banda della memoria.
- [Meta, i consigli di Arm](https://developers.meta.com/horizon/blog/top-tips-from-arm-for-vr-asset-optimization/): le mipmap tolgono l'aspetto sgranato dell'aliasing.

In VR quasi tutto cambia distanza: ti avvicini, ti allontani, giri la testa. Le uniche texture senza mipmap sono quelle della UI che non cambia misura. Quando le accendi, il metro sale di un terzo: è il prezzo, e conviene pagarlo.

**La cura · accendile.**
1. Seleziona tutte le texture di `Texture/Ingresso` e la centralina.
2. Apri la tendina **Advanced** e metti la spunta a **Generate Mipmap**.
3. Premi **Apply**.

Fai lo stesso con le texture di `Texture/Strada` e con quelle di `Texture/Murales`. Poi guarda il **Display 3**: l'asfalto e i mattoni in fondo al vicolo non tremolano più.

**Il filtro.** Il **Filter Mode** decide come la scheda video mescola i pixel vicini. **Trilinear** fa come **Bilinear**, ma sfuma anche fra una mipmap e l'altra ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Meta: il filtro trilineare di solito è una buona idea in VR; costa, ma ne vale la pena ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)).

L'asfalto si vede di sbieco, e di sbieco una texture si sfoca. Lì aiuta l'**Aniso Level**, il filtro **anisotropico**. Unity: va bene per i pavimenti e il terreno, ma costa ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Meta lo concede con misura: un solo campionamento anisotropico per pixel ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)). Un campionamento è una lettura della texture. Quindi l'anisotropico va solo sul colore dell'asfalto, non sulla sua normal map.

Prova:
1. Seleziona il colore dell'asfalto, `asphalt_02_diff`, in `Texture/Strada`.
2. Metti **Aniso Level** a 2, premi **Apply** e guarda il **Display 3**.
3. Poi a 4, poi a 8, e guarda ogni volta.

Meta non dà un numero: scegli tu il più basso che basta.

**Il metro, dopo.** Rilancia **RUFA ▸ Strumenti ▸ Texture: memoria sul visore (scena aperta)** e scrivi il totale nel file, accanto a «dopo». Il cartello dice **50 MB**: devi starci dentro, senza cancellare né spostare niente. Se non ci stai, nella tabella cerca le texture più pesanti: forse una ha ancora **Read/Write**, o una **Max Size** più grande di quella che serve. Controlla anche che le texture della strada siano a 1024. E ricordati la regola di Meta: sul visore, oltre 2048 è troppo.

**Le foto del dopo.** Una per pagina, coi pulsanti del tutorial: `ingresso-vicino-dopo.jpg` e `ingresso-lontano-dopo.jpg`. Poi il curatore, col compagno di banco, come nella sezione 10.

Una cosa da sapere: le foto le fa il PC, coi formati del PC, il DXT e il BC7. L'ASTC lo vedi davvero solo sul visore. La dimensione e le mipmap si giudicano bene anche sul PC; la differenza fra i blocchi dell'ASTC te la mostra la build.

## 8. Il laboratorio: le UV della centralina in Blender
Sul **Display 4**, `Camera Centralina` inquadra la centralina elettrica, in fondo all'ingresso. Il suo colore viene da una texture 4096 × 4096. Ma della texture usa pochissimo: il resto è vuoto, pixel pagati e mai visti. E il retro, contro il muro, che nessuno vede, ha più pixel del davanti. La cura si fa dove nasce il problema, nel programma 3D.

**Le UV che sprecano.** Le **UV** sono la superficie del modello stesa sul piano, come un vestito scucito: dicono dove va ogni pezzo della superficie sulla texture. Ogni pezzo staccato è un'**isola**. Le regole per una texture che non spreca:
- tutte le isole con la stessa densità: nessun pezzo più fitto degli altri per caso;
- più spazio a quello che si guarda, quasi niente a quello che non si vede;
- un **margine** fra le isole. Il manuale di Blender lo spiega col filtro delle texture e con le mipmap: senza margine mescolano i colori di due isole vicine, e sulle cuciture si vede una riga ([Blender, il bake](https://docs.blender.org/manual/en/4.0/render/cycles/baking.html));
- il quadrato pieno: lo spazio vuoto pesa come quello usato.

Nel file delle misure scrivi a occhio quanto spazio usano le UV della centralina.

**Come si fa.** In Blender fai una seconda mappa UV e la sistemi con le regole qui sopra. Poi fai un **bake**: Blender fotografa il colore della centralina com'è adesso, con la texture vecchia sulle UV vecchie, e lo ridipinge su un'immagine nuova da 1024 × 1024, seguendo le UV nuove. Alla fine cancelli la mappa vecchia ed esporti. Stesso aspetto, un sedicesimo della memoria.

**Il prima.** Fai la foto del prima col pulsante del tutorial: `centralina-prima.jpg`.

**Una cosa da sapere sull'editor delle UV.** L'editor delle UV mostra solo le facce selezionate nella vista 3D. E i comandi del suo menu **UV** lavorano sulle UV selezionate, quelle in arancione. Per questo i passi qui sotto ti fanno premere **A** anche nell'editor delle UV.

**In Blender · importa.**
1. Apri Blender. Col mouse sulla vista 3D premi **A**: il cubo, la camera e la luce della scena nuova sono selezionati. Premi **Canc**, e spariscono.
2. Dal menu **File ▸ Import ▸ FBX (.fbx)** apri `centralina.fbx`. Sta nella cartella del tuo progetto, cioè dentro la cartella `sandbox` della tua copia, in `Assets/Samples/RUFA Core/Lezione 09 - Texture/Laboratorio`.
3. Clicca la centralina. Blender la importa già selezionata, ma per i passi che seguono deve essere anche l'oggetto attivo, col contorno più chiaro.
4. In alto passa al workspace **UV Editing**: a sinistra l'editor delle UV, a destra la centralina. Blender entra da solo in **Edit Mode**.

**In Blender · la mappa nuova.**
1. Con la centralina selezionata, a destra apri le **Object Data Properties**, l'icona verde a triangolo.
2. Nel pannello **UV Maps** premi **+**. Blender copia la mappa e chiama la copia `UVMap.001`. È già evidenziata: da adesso lavori su lei.
3. Accanto a ogni mappa c'è l'icona di una macchina fotografica: dice quale mappa usa il rendering ([Blender, le mappe UV](https://docs.blender.org/manual/en/4.0/modeling/meshes/uv/uv_texture_spaces.html)). Resta sulla mappa vecchia, `UVMap`. Non toccarla: è la mappa da cui il bake leggerà la texture vecchia.

**In Blender · stessa densità.**
1. In alto a sinistra nella vista 3D il menu del modo dice **Edit Mode**. Se dice **Object Mode**, passa il mouse sulla centralina e premi **Tab**. Poi, col mouse sulla centralina, premi **A** per selezionare tutto.
2. Passa il mouse sull'editor delle UV, a sinistra, e premi di nuovo **A**: anche le isole sono tutte selezionate.
3. Nell'editor delle UV, menu **UV ▸ Average Islands Scale**.

Le isole cambiano misura: adesso ogni isola ha la stessa densità di tutte le altre ([Blender, modificare le UV](https://docs.blender.org/manual/en/4.0/modeling/meshes/uv/editing.html)).

**In Blender · il davanti.** Il davanti della centralina è quello che si guarda: dagli più spazio.
1. Col mouse sulla vista 3D premi **3** sopra la tastiera, per selezionare le facce. Clicca lo sportello davanti, quello con gli adesivi, e premi **L**: Blender prende tutto il pezzo.
2. Nell'editor delle UV premi **A**, poi **S**, **2** e **Invio**: la sua isola diventa grande il doppio.
3. Col mouse sulla vista 3D premi **A**: di nuovo tutto selezionato.

**In Blender · Pack Islands.**
1. Nell'editor delle UV, menu **UV ▸ Pack Islands**. Si apre una finestra con le opzioni.
2. Metti **Margin Method** su **Fraction** e **Margin** a 0.005. Il resto lascialo com'è, e conferma.
3. Controlla: menu **Select ▸ Select Overlap**. Se non si seleziona niente, nessuna isola sta sopra un'altra.

Le isole ora riempiono il quadrato, col margine fra l'una e l'altra ([Blender, modificare le UV](https://docs.blender.org/manual/en/4.0/modeling/meshes/uv/editing.html)).

**In Blender · l'immagine nuova.**
1. Nell'editor delle UV, menu **Image ▸ New**. Chiamala `centralina_1024`, metti **Width** e **Height** a 1024, togli la spunta ad **Alpha** e premi **OK** ([Blender, le immagini](https://docs.blender.org/manual/en/4.0/editors/image/editing.html)).
2. In alto passa al workspace **Shading**. In basso c'è l'editor dei nodi del materiale.
3. Col mouse sull'editor dei nodi premi **Shift+A ▸ Texture ▸ Image Texture**, e appoggia il nodo nel vuoto. Nel suo menu delle immagini scegli `centralina_1024`. Non collegarlo a niente: è il foglio su cui Blender cuocerà il colore. Lascialo selezionato: deve essere l'ultimo nodo che hai cliccato, perché Blender cuoce nell'immagine del nodo attivo.

**In Blender · il bake.** Il **bake** fotografa il colore della centralina com'è adesso e lo ridipinge sull'immagine nuova, seguendo le UV nuove.
1. A destra apri le **Render Properties**, l'icona della macchina fotografica vista da dietro. Metti **Render Engine** su **Cycles**.
2. Apri il pannello **Bake**. Metti **Bake Type** su **Diffuse**. Sotto, fra i contributi, lascia la spunta solo a **Color**: togli **Direct** e **Indirect**. Così Blender cuoce solo il colore, senza la luce della scena.
3. Più sotto, nel margine, metti **Type** su **Adjacent Faces** e **Size** a 16 px. Il bake allunga il colore oltre il bordo di ogni isola, prendendolo dalle facce vicine: così il filtro e le mipmap non pescano il vuoto fra un'isola e l'altra.
4. Premi **Bake**. In pochi secondi l'immagine nuova si riempie ([Blender, il bake](https://docs.blender.org/manual/en/4.0/render/cycles/baking.html)).

**In Blender · salva ed esporta.**
1. Nell'editor delle immagini, a sinistra, guarda che l'immagine aperta sia `centralina_1024`: se no, sceglila nel menu delle immagini. Poi menu **Image ▸ Save As**. Lascia spenta **Save As Render**, che cambierebbe i colori ([Blender, le immagini](https://docs.blender.org/manual/en/4.0/editors/image/editing.html)). Salvala come PNG in `Assets/Samples/RUFA Core/Lezione 09 - Texture/Laboratorio`, col nome `centralina_1024.png`.
2. Nelle **Object Data Properties**, nel pannello **UV Maps**, clicca la mappa vecchia, `UVMap`, e premi **−**: Unity legge solo la prima mappa, e deve essere la nuova. In Blender la centralina ora sembra pasticciata, perché la texture vecchia legge le UV nuove. È normale: in Unity userà la texture nuova.
3. Premi **Tab** per uscire dall'**Edit Mode**: il menu del modo dice **Object Mode**.
4. **File ▸ Export ▸ FBX (.fbx)**. Nel riquadro a destra, sotto **Include**, spunta **Selected Objects**: esporti solo la centralina. Sotto **Transform**, in **Apply Scalings**, scegli **FBX Units Scale**: se no la centralina arriva in Unity cento volte più piccola ([Blender, FBX](https://docs.blender.org/manual/en/4.0/addons/import_export/scene_fbx.html)).
5. Salva sopra `centralina.fbx`, nella stessa cartella, con lo stesso nome.

**In Unity · la centralina nuova.**
1. Torna in Unity: la centralina e la sua immagine nuova si importano da sole.
2. Seleziona `centralina_1024` nella finestra **Project**, in `Laboratorio`. Unity le ha già dato la compressione e le mipmap. Se no, **Compression** su **Normal Quality**, **Generate Mipmap** acceso, e **Apply**.
3. Seleziona il materiale `centralina`, nella cartella `Materiali` del vicolo, e trascina `centralina_1024` sul quadratino della **Base Map**.

La pagina del tutorial controlla due cose. Le UV nuove: dentro il quadrato, senza isole sovrapposte, e abbastanza piene. E la texture della centralina: non più grande di 1024.

**Il dopo.** Guarda il **Display 4**: la centralina è uguale a prima, e il davanti tiene tutto il suo dettaglio. Con un sedicesimo della memoria: 1024 × 1024 pixel invece di 4096 × 4096. Fai la foto del dopo, `centralina-dopo.jpg`. Nel file scrivi la memoria della texture prima e dopo, che leggi nella tabella del metro, e quanto spazio usano le UV adesso.

**Se qualcosa va storto.** In Blender ricomincia in un file nuovo: **File ▸ New ▸ General**, e importa di nuovo la centralina. Finché non hai salvato sopra `centralina.fbx`, l'originale è intatto. Se l'hai già sovrascritto, l'originale sta anche nella cartella del nucleo. Nell'Esplora file, dentro la cartella della tua copia, apri `sandbox/Packages/com.rufa.core/Samples~/Lezione 09 - Texture/Laboratorio` e copia `centralina.fbx` sopra quello del vicolo. Se avevi già messo `centralina_1024` nel materiale, rimettici la texture vecchia, `centralina`.

La centralina riesportata sta nella tua copia del vicolo: `git aggiorna` non la tocca.

## 9. Trucchi del mestiere
Nel programma 3D, prima che la texture arrivi in Unity:
- **Le trim sheet.** Nei kit di facciate, come quelli della raccolta da cui vengono i modelli del vicolo, cornici, davanzali e stipiti stanno su una texture sola a strisce, che si ripete. Una texture veste tutta la facciata.
- **Le texture che si ripetono**, coi dettagli sopra. L'asfalto del vicolo è una texture di due metri, ripetuta per tutto il vicolo.
- **L'atlas**: più oggetti su una texture sola. Meta: condividi i materiali e usa un atlas quando puoi ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)). L'hai fatto nella lezione 7.
- **I canali impacchettati**: metallo, occlusione e lucidità in una texture sola, come le `_metallo` del vicolo. Lo stesso file sta in due caselle del materiale, quella del metallo e quella dell'occlusione, e in memoria conta una volta.
- **Le UV specchiate**: le metà uguali di un oggetto possono usare gli stessi pixel. Nella mappa della luce no: l'hai visto nella lezione 8.
- **Niente pixel a quello che non si vede**: il retro contro il muro, il fondo appoggiato a terra.
- **I lati a potenza di due**: 512, 1024, 2048. Le mipmap si dimezzano pulite, fino a un pixel. Se un lato non è una potenza di due, Unity porta l'immagine alla potenza di due più vicina, con **Non Power of 2** ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Succede ai murales del vicolo.
- **I rilievi nella normal map.** Meta consiglia di pensare a come il dettaglio della geometria apparirà cotto nella normal map. E più in generale: cuoci nelle texture più dettagli che puoi ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)).

In Unity e sul visore:
- **La scheda Android per le eccezioni**: una **Max Size** più piccola o un blocco diverso solo sul visore.
- **Read/Write sempre spento**, se nessuno script legge la texture ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)).
- **Il Global Mipmap Limit.** Sta in **Edit ▸ Project Settings ▸ Quality**, e abbassa tutte le texture di una o più mipmap, per i dispositivi più deboli. Meta vuole che nel progetto resti su **Full Resolution**. I **Mipmap Limit Groups** proteggono le texture importanti: un gruppo può restare a piena risoluzione.
- **Il Mipmap Streaming** carica solo le mipmap che servono alla camera. Unity parte con un budget di 512 MB. Meta: ti fa fissare un budget per tutte le texture, che ti tiene sotto il limite della memoria ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)).
- **Le Asset Import Overrides.** Nei **Build Profiles** abbassano tutte le texture mentre lavori su un progetto grande: le importazioni diventano veloci.
- **La UI.** La UI che non cambia misura non vuole mipmap ([Unity, le mipmap](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-mipmaps-introduction)). Se deve restare nitida, in una sua pagina del 2018 Meta suggeriva anche di non comprimerla.
- **Il Memory Profiler**, il package di Unity, fotografa la memoria e ti mostra ogni texture. Meta lo indica per seguire la memoria dell'app ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)).
- **Sul visore.** L'**OVR Metrics Tool**, come nella lezione 5. Poi `gpumeminfo`, che ogni secondo somma la memoria della scheda video, tipo di risorsa per tipo di risorsa ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)). E il **Quest Runtime Optimizer** di Meta, che elenca le texture caricate, dalla più pesante.
- **L'APK.** Sullo store di Meta può pesare al massimo 1 GB: le texture compresse servono anche lì ([Meta, pubblicare l'APK](https://developers.meta.com/horizon/resources/publish-apk/)).

## 10. Il giro del curatore
Per ogni tratto il giro è lo stesso dell'ingresso:
1. apri la scena, col pulsante del tutorial;
2. fai le due foto del prima, una per pagina;
3. lancia il metro e scrivi il totale nel file, accanto a «prima»;
4. la cura: compressione, normal map e mappe dei dati, **Read/Write**, densità, mipmap;
5. di nuovo il metro nel file, e le due foto del dopo.

Quando Unity chiede se salvare la scena di prima, rispondi **Save**. Alla fine di ogni tratto salva con **Ctrl+S**.

**Le regole della cura.** Si cambiano solo le impostazioni d'importazione delle texture: **Max Size**, il formato e la compressione nelle schede **Default** e **Android**, **Generate Mipmap**, **Texture Type**, **sRGB (Color Texture)**, **Read/Write**, il filtro e **Preserve Coverage**. Non si cancella, non si sposta e non si sostituisce niente. I file delle immagini non si toccano: niente immagini rimpicciolite in un programma di grafica. La pagina della memoria controlla anche che ogni texture sia ancora una del vicolo.

**Il curatore indovina.** Il curatore è il tuo compagno di banco. Gli mostri le due foto da vicino a tutto schermo, nell'ordine che decidi tu e senza fargli vedere i nomi dei file. Lui prova a indovinare qual è la curata.
- Se non ci riesce, la cura è perfetta: stesso aspetto, molta meno memoria.
- Se vede il murale sfocato o a quadretti, hai esagerato: su quella texture torna indietro di una **Max Size**.

Poi le due foto da lontano. Qui la curata si riconosce: è più pulita, senza tremolio. Scrivi nel file cosa ha risposto, tratto per tratto. Poi scambiatevi i ruoli.

Le foto le fa il PC: la differenza fra i blocchi dell'ASTC si vede solo sul visore.

**I tre tratti della verifica.** La strada l'hai già curata nell'ingresso: le sue texture sono le stesse in tutti i tratti. Se la memoria di un tratto non ci sta, controlla che le texture della strada siano a 1024. Il murale di ogni tratto sta in `Texture/Murales`, non nella cartella del tratto: curalo anche lui, a 2048 e su **High Quality**, perché conta nel budget. E in ogni tratto le normal map e le mappe dei dati hanno la loro pagina, come nell'ingresso.
- **Le saracinesche**, scena `Saracinesche`, budget 25 MB. Cose di tutte le misure: saracinesche di cinque metri e bombolette di venti centimetri. Il brief è quello dell'ingresso, da 150 a 2400 pixel per metro. Qualche oggetto ha più parti, come lo stereo, col corpo e le casse: il metro della densità scrive un numero per parte, e devono stare tutti nel brief.
- **Il cancello**, scena `Cancello`, budget 35 MB. Prima del cancello c'è una rete metallica: una texture coi buchi. Dove l'alfa è trasparente, la scheda video non disegna niente, e attraverso la rete si vedono gli «Iris». Accendi le mipmap e guarda la rete sul **Display 3**: da lontano si assottiglia, quasi sparisce. Le copie piccole mescolano i pixel pieni coi buchi, e la trasparenza cresce. Per questo Unity ha **Preserve Coverage**: tiene la stessa parte di pieni in ogni mipmap ([Unity, il tipo di texture Default](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default)). Seleziona il colore della rete, il PNG di `Texture/Cancello`. Sotto **Generate Mipmap** spunta **Preserve Coverage**: compare solo con **Generate Mipmap** acceso. Metti **Alpha Cutoff** a 0.5, la stessa soglia del materiale, e premi **Apply**. Meta ricorda che le texture coi buchi costano: usale solo dove servono ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)). Poi l'auto sotto il telo. Lo studio, per risparmiare, ha rimpicciolito proprio lei, la cosa più grande del vicolo, e ora è sotto il brief: alza la **Max Size** delle sue texture a 2048.
- **La scala antincendio**, scena `Scala`, budget 15 MB. Qui si guarda in alto, e quasi tutto è lontano: anche il murale, in alto sulla facciata. Il brief cambia: da 60 a 600 pixel per metro. Per le cose lontane va bene anche il blocco più grande: **Compression** su **Low Quality**, cioè ASTC 8 × 8. E per la **Max Size** spesso basta 512.

## 11. La consegna
Tutto in `Consegne/L09/`:
- `misure.md`, dal pulsante del tutorial, senza nessun «da scrivere»;
- le foto del vicolo, quattro per tratto: `ingresso-vicino-prima.jpg`, `ingresso-vicino-dopo.jpg`, `ingresso-lontano-prima.jpg` e `ingresso-lontano-dopo.jpg`, e lo stesso con `saracinesche-`, `cancello-` e `scala-`;
- le foto del laboratorio: `centralina-prima.jpg` e `centralina-dopo.jpg`;
- le foto del tuo progetto: `progetto-prima.jpg` e `progetto-dopo.jpg`, dalla tua `Camera foto`.

Il file delle misure è fatto così:

```
# Le misure della lezione 9

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. Le foto stanno in questa cartella.

## Il vicolo
Il conto a mano della texture del topo: «da scrivere»
L'ingresso, la memoria delle texture sul visore prima: «da scrivere»
L'ingresso, la memoria delle texture sul visore dopo: «da scrivere»
Le saracinesche, la memoria prima e dopo: «da scrivere»
Il cancello, la memoria prima e dopo: «da scrivere»
La scala antincendio, la memoria prima e dopo: «da scrivere»
Il curatore, da vicino ha riconosciuto la foto curata? E da lontano? In ogni tratto: «da scrivere»

## Il laboratorio
La centralina, quanto spazio usavano le UV prima e quanto dopo: «da scrivere»
La centralina, la memoria della texture prima e dopo: «da scrivere»

## Il tuo progetto
La memoria delle texture sul visore prima: «da scrivere»
Cosa hai cambiato: «da scrivere»
La memoria delle texture sul visore dopo: «da scrivere»
Le texture che hai tenuto a 2048 o più, e perché: «da scrivere»
```

**Il tuo progetto.** Il pulsante del tutorial apre la scena del tuo progetto. Usa la `Camera foto` delle lezioni precedenti. Se non c'è, rifalla:
1. Nella Scene view inquadra il punto che conta di più, all'altezza degli occhi.
2. Dal menu in alto scegli **GameObject ▸ Camera** e rinomina la camera `Camera foto`.
3. Con la camera selezionata scegli **GameObject ▸ Align With View**: la camera prende l'inquadratura della Scene view.
4. Nell'Inspector della camera metti **Target Display** su **Display 2**.

Lancia il metro sulla tua scena e scrivi il totale nella parte del progetto. Fai la foto del prima col pulsante del tutorial. Poi la cura, texture per texture, dalla più pesante della tabella:
- la **Max Size** giusta per la sua densità, misurata col metro della densità;
- **Compression** su **Normal Quality**; **High Quality** per quello che si guarda da vicino, **Low Quality** per quello che sta lontano;
- **Generate Mipmap** acceso, tranne la UI che non cambia misura;
- **Normal map** per le normal map, **sRGB** spento per le mappe dei dati;
- **Read/Write** spento, se nessuno script legge la texture.

Per le texture che non contano c'è una scorciatoia: selezionale e usa **RUFA ▸ Strumenti ▸ Texture: preset mobile 1024 (selezione)**. Accende le mipmap, mette **Compression** su **Normal Quality** e **Max Size** a 1024, e nella scheda **Android** l'ASTC 6 × 6. Non tocca **Read/Write**, il tipo e **sRGB**: quelli li controlli tu. Per quelle che tieni a 2048 c'è **RUFA ▸ Strumenti ▸ Texture: preset mobile 2048 (selezione)**. Quelle che contano le curi a mano.

Poi il metro di nuovo, il totale nel file, e la foto del dopo. Chi vuole fa la build per il visore e guarda quanto pesa l'APK prima e dopo. Nel file, per ogni texture che hai tenuto a 2048 o più, scrivi perché.

Per il tuo progetto non c'è un budget: né Meta né Unity danno un numero per le texture. Se il tuo progetto è già leggero, va bene lo stesso: la consegna chiede di misurare, curare e scrivere cosa hai fatto e perché.

A fine lezione, `git salva "Lezione 09"`.

## 12. I budget nella vita vera
- **Meta, la memoria dell'app.** Sul Quest 3S un'app può usare al massimo 5,75 GiB, misurati come PSS ([Meta, la memoria](https://developers.meta.com/horizon/essentials/memory-ram/)). Le texture ci stanno dentro, insieme a tutto il resto, perché la memoria della scheda video è la stessa ([Meta, il blog sulla memoria del Quest](https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/)).
- **Meta, la grandezza.** Oltre 2048 × 2048, su un visore, la risoluzione è eccessiva ([Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/)).
- **Meta, l'APK.** Al massimo 1 GB ([Meta, pubblicare l'APK](https://developers.meta.com/horizon/resources/publish-apk/)).
- **Nessun numero per le texture.** Nelle pagine che ho letto, né Meta né Unity danno un budget in MB per le texture di una scena, né una densità in pixel per metro. I 512 MB del **Mipmap Streaming** sono il valore di partenza di Unity, non una regola. Quindi il budget delle texture lo decide lo studio, o il cliente: quanti MB per livello, quanti pixel per metro, quale **Max Size**. Come il nostro festival, coi cartelli.
- **Il brief viene dal visore.** I 20 pixel per grado del Quest 3S dicono quanti pixel per metro il visore può mostrare a ogni distanza ([Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/)). Il massimo del brief viene da lì, dal punto più vicino a cui arrivi.
- **Lo studio.** Ti dirà la densità del progetto, la **Max Size** per ogni tipo di oggetto e i formati. È uno dei budget della guida di stile, come i triangoli, i materiali e le lightmap.

## 13. Problemi comuni
- **Il primo compito resta Da fare.** I modelli del vicolo non ci sono ancora: chiudi Unity, lancia `git aggiorna` un'altra volta e riapri. Unity Hub deve essere aperto.
- **Il vicolo ci mette tanto ad aprirsi.** Le texture sono tante e grandi, e arrivano col «tutto al massimo». Aspetta, senza chiudere Unity.
- **Il vicolo non è come lo descrive il tutorial.** Manca qualcosa, un nome è diverso, o un compito resta Da fare anche con la cura giusta. Forse la tua copia del vicolo è più vecchia di quella del corso. Cancella la cartella `Assets/Samples/RUFA Core/Lezione 09 - Texture` e premi di nuovo **Apri il vicolo**. Le cure fatte lì dentro si perdono; le foto e il file delle misure restano.
- **Hai cambiato un'impostazione e il compito resta Da fare.** Non hai premuto **Apply**: finché non lo premi, Unity non reimporta la texture. Se selezioni un'altra cosa prima, Unity ti chiede cosa fare delle impostazioni non applicate: rispondi **Apply**.
- **Sotto la casella Normal Map del materiale c'è il pulsante Fix Now.** La texture in quella casella non è di tipo **Normal map**. Premi **Fix Now**, oppure seleziona la texture, metti **Texture Type** su **Normal map** e premi **Apply**.
- **La memoria non scende sotto il budget.** Nella tabella del metro guarda le texture più pesanti. Forse hanno ancora **Read/Write** acceso, che raddoppia: col budget del cliente, anche una cura giusta con **Read/Write** acceso non ci sta. O una **Max Size** più grande di quella che serve. O sono ancora senza compressione: il formato dice RGB24 o RGBA32. Nei tratti da soli guarda anche il murale, e che le texture della strada siano a 1024.
- **Dopo le mipmap il metro è salito.** È giusto: le mipmap pesano un terzo in più. È il prezzo.
- **Il compito della densità resta Da fare.** Un oggetto è fuori dal brief. Rilancia il metro della densità: ogni parte di ogni oggetto deve stare dentro, anche la più piccola. Se un oggetto è sotto il minimo, alza la sua **Max Size**.
- **Il murale da vicino è sfocato o a quadretti.** La **Max Size** è troppo bassa, o la compressione è su **Low Quality**. Per i murales: 2048 e **High Quality**.
- **La rete sparisce da lontano.** La sua texture ha le mipmap, ma non **Preserve Coverage**. Seleziona il PNG della rete, spunta **Preserve Coverage** sotto **Generate Mipmap**, e premi **Apply**.
- **Non trovi Preserve Coverage.** Compare solo con **Generate Mipmap** acceso. E **Alpha Cutoff** compare solo con **Preserve Coverage** acceso.
- **Hai messo un'altra immagine al posto di una texture, e la pagina della memoria resta Da fare.** La pagina vuole le texture del vicolo: annulla il cambio e cura le impostazioni.
- **Il compito resta Da fare, e la cura è giusta.** Nel tratto qualcosa è stato spostato, spento o cancellato: annulla con **Ctrl+Z**, o chiamami.
- **Nell'Inspector il formato è ASTC, e i tuoi pesi sono diversi da quelli del compagno.** Il tuo editor è rimasto su Android dopo una build per il visore, e l'Inspector ti dà il peso per Android. **File ▸ Build Profiles**, **Windows**, **Switch Platform**: la pagina «L'editor sul PC» del tutorial lo controlla. Il metro non cambia: conta sempre per il visore.
- **La foto è nera o vuota.** Premi di nuovo il pulsante: subito dopo aver aperto la scena, la prima foto può uscire senza oggetti.
- **In Blender un comando delle UV non cambia niente.** Le UV non sono selezionate: passa col mouse sull'editor delle UV, premi **A** e rifai il comando. E guarda il menu del modo: deve dire **Edit Mode**.
- **Dopo il bake l'immagine nuova è vuota, o nera.** L'ultimo nodo selezionato non era `centralina_1024`, e Blender ha cotto altrove. Ricomincia in un file nuovo: il bake può aver scritto sulla texture vecchia.
- **Dopo il bake l'immagine nuova è a pezzi.** Hai cambiato le UV di `UVMap` invece di `UVMap.001`, o hai spostato la macchina fotografica su `UVMap.001`. Il bake legge la texture vecchia attraverso la mappa con la macchina fotografica, e quella mappa deve restare la vecchia, intatta. Ricomincia in un file nuovo.
- **La centralina nuova è più scura, o ha delle ombre.** Nel bake erano accesi **Direct** o **Indirect**. Rifai il bake con la sola spunta a **Color**.
- **In Blender, dopo aver cancellato `UVMap`, la centralina sembra pasticciata.** È normale: la texture vecchia ora legge le UV nuove. In Unity, con la texture nuova, torna a posto.
- **In Unity la texture nuova è a pezzi sulla centralina.** La prima mappa UV è ancora `UVMap`: non l'hai cancellata, o hai cancellato `UVMap.001`. In Blender deve restare solo `UVMap.001`: rifai il lavoro ed esporta di nuovo.
- **In Unity non c'è `centralina_1024`.** Non l'hai salvata, o l'hai salvata in un'altra cartella: in Blender **Image ▸ Save As**, nella cartella `Laboratorio` del vicolo.
- **La centralina è minuscola.** Hai esportato senza **Apply Scalings: FBX Units Scale**: rifai l'esportazione.
- **Nel modello esportato c'è anche altro.** Mancava **Selected Objects**: rifai l'esportazione con la sola centralina selezionata.
- **La centralina non cambia.** Hai salvato con un altro nome o in un'altra cartella: il file deve essere `centralina.fbx`, nella cartella `Laboratorio` del vicolo.
- **Nel tuo progetto una texture non si lascia cambiare.** È dentro il modello, nel file FBX. Seleziona il modello, scheda **Materials**, premi **Extract Textures** e scegli una cartella: le texture diventano file a parte, che puoi curare.

## Fonti
**Meta**
- Meta, il blog sulla memoria del Quest: la texture 4K da 67 MB, la memoria della scheda video dentro quella dell'app, la copia che raddoppia la memoria, `gpumeminfo`, il Memory Profiler, lo streaming delle texture: https://developers.meta.com/horizon/blog/getting-a-handle-on-meta-quest-memory-usage/
- Meta, il confronto dei visori: la memoria del Quest 3S, i pixel per occhio e i pixel per grado: https://developers.meta.com/horizon/resources/compare-devices/
- Meta, la memoria: il limite di un'app sul Quest 3S, il PSS, il Low Memory Kill: https://developers.meta.com/horizon/essentials/memory-ram/
- Meta, «Best practices for VR»: oltre 2048 × 2048 la risoluzione è eccessiva: https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/
- Meta, «Android Development», le regole per le app autonome: l'ASTC, le mipmap, il filtro trilineare e quello anisotropico, l'alpha test, l'atlas, le texture dell'Asset Store, i dettagli cotti nelle texture: https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/
- Meta, i consigli di Arm per gli asset in VR: i blocchi dell'ASTC, le mipmap e l'aliasing: https://developers.meta.com/horizon/blog/top-tips-from-arm-for-vr-asset-optimization/
- Meta, gli errori di rendering comuni: la risoluzione e la distanza: https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/
- Meta, pubblicare l'APK: il limite di 1 GB: https://developers.meta.com/horizon/resources/publish-apk/

**Unity**
- Unity 6.3, ridurre il lavoro di CPU e GPU: le texture compresse e la banda: https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/optimizing-graphics-performance
- Unity 6.3, le impostazioni per piattaforma dell'importer: l'ASTC su Android, le tre qualità, la scheda Android: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/class-texture-importer/type-specific
- Unity 6.3, i formati delle texture e i bit per pixel: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/texture-formats-reference
- Unity 6.3, i fondamenti della compressione: il formato con meno bit per pixel, il Crunch: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-compression-formats/fundamentals
- Unity 6.3, le mipmap: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/texture-mipmaps-introduction
- Unity 6.3, il tipo di texture Default (sRGB, Read/Write, Generate Mipmap, Preserve Coverage, Alpha Cutoff, Filter Mode, Aniso Level, Non Power of 2): https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-reference/texture-type-default
- Unity, la configurazione del progetto e gli asset: https://unity.com/how-to/project-configuration-and-assets

**Blender**
- Blender 4.0, modificare le UV (Average Islands Scale, Pack Islands): https://docs.blender.org/manual/en/4.0/modeling/meshes/uv/editing.html
- Blender 4.0, le mappe UV (la mappa evidenziata, la macchina fotografica del rendering): https://docs.blender.org/manual/en/4.0/modeling/meshes/uv/uv_texture_spaces.html
- Blender 4.0, il bake di Cycles (Diffuse, i contributi, il margine): https://docs.blender.org/manual/en/4.0/render/cycles/baking.html
- Blender 4.0, le immagini nell'editor delle immagini (New, Save As): https://docs.blender.org/manual/en/4.0/editors/image/editing.html
- Blender 4.0, importare ed esportare FBX: https://docs.blender.org/manual/en/4.0/addons/import_export/scene_fbx.html
