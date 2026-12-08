# Lezione 10 — Il rendering nel salotto dei videogiochi: la guida

Questa è la guida da tenere aperta mentre lavori. Ci ho messo le stesse procedure del tutorial, tutte in un posto solo e in ordine, il laboratorio di Blender passo per passo, le prove sul visore e i trucchi del mestiere. E ci ho messo tutte le regole che Meta e Unity danno sul modo in cui il visore disegna. Ogni regola ha il suo link, e in fondo trovi l'elenco completo delle fonti.

## 1. Il cliente e il budget
Oggi lavori per un festival di videogiochi indipendenti. Il festival vuole sul Quest 3S un salotto degli anni '80: si entra, si guardano le TV coi giochi accesi, si legge il manifesto del festival. I modelli vengono da Poly Haven. Sono modelli CC0, cioè liberi: si possono usare e cambiare senza chiedere il permesso.

Le lezioni scorse hanno curato le cose della scena. Oggi curi il **rendering**: il modo in cui il visore disegna l'immagine. Quanti pixel disegna, quante volte passa sull'immagine intera, quante camere disegnano la scena, e le impostazioni che il Quest ha apposta.

**Come il trailer.** Il festival ha passato il salotto a uno studio che fa trailer, e lo studio l'ha fatto «come il trailer», con tutti gli effetti:
- **il look da videocassetta**: l'alone attorno alle luci (**Bloom**), i colori che si separano ai bordi (**Chromatic Aberration**), la lente storta (**Lens Distortion**), la grana (**Film Grain**), gli angoli scuri (**Vignette**), lo sfocato di quello che è lontano (**Depth Of Field**), la scia quando giri la testa (**Motion Blur**) e i colori ritoccati (**Color Adjustments**). Sono effetti di **post-processing**: Unity li aggiunge dopo, sull'immagine già disegnata;
- **le TV vive**: la TV grande mostra un gioco, la TV piccola il divano, come le videocamere degli anni '80. Per farlo, ogni TV ha una camera che disegna dal vivo, a ogni frame;
- **le righe sottili**: la tapparella, le antenne della TV, i cavi. Senza un antialiasing fanno le scalette.

Sul PC è bello. Sul visore va a scatti. Tutte queste parole te le spiego nelle sezioni dalla 4 alla 7.

**Il budget.** Oggi il budget non è in MB: è il tempo. Il cliente vuole 90 Hz: il Quest 3S mostra 90 immagini al secondo, e ogni frame ha **11,1 ms** ([Meta, Basic Optimization Workflow](https://developers.meta.com/horizon/documentation/unity/po-perf-opt-mobile/)). In quegli 11,1 ms la scheda video del visore, la **GPU**, deve disegnare tutto, e le immagini sono due: una per occhio. Se non ce la fa, il visore ripete il frame vecchio, e l'immagine va a scatti. Il cartello sul muro te lo ricorda.

Il tempo si misura sul visore. Sul PC l'editor disegna con la GPU del PC, che è un'altra macchina, molto più forte: i tempi del PC non dicono niente del Quest. Per questo, alla fine, fai la build e misuri sul visore, con un pannello sul polso. Lo trovi nella sezione 11.

**Le regole di Meta.**
- [Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/): il Quest 3S ha uno schermo da 1832 × 1920 pixel per occhio, 20 pixel per grado, e va a 90 o a 120 Hz.
- [Meta, Basic Optimization Workflow](https://developers.meta.com/horizon/documentation/unity/po-perf-opt-mobile/): a 90 Hz il frame dura 11,1 ms.
- [Meta, il render scale](https://developers.meta.com/horizon/documentation/unity/os-render-scale/): a render scale 1,0 l'immagine di ogni occhio è 1680 × 1760 pixel; a 1,5 diventa 2520 × 2640. Oltre circa 1,09, il Quest 3S guadagna nitidezza solo nei dettagli più piccoli di un pixel dello schermo: «a livello sub-pixel».
- [Meta, le statistiche di OVR Metrics](https://developers.meta.com/horizon/documentation/unity/ts-ovrstats/): più pixel vuol dire più tempo negli shader dei pixel. I livelli del foveated rendering sono «0 = Off, 1 = Low, 2 = Medium, 3 = High, 4 = High Top». I compositor layer, i livelli che il sistema del visore disegna sopra l'immagine dell'app, non risentono del foveated. Scegli il livello più accettabile a vista per il guadagno che ti serve.
- [Meta, gli algoritmi che la GPU fa bene](https://developers.meta.com/horizon/documentation/unity/gpu-improved-algorithms/): sul Quest l'MSAA 4x è estremamente economico, e Meta lo raccomanda.
- [Meta, la configurazione del progetto](https://developers.meta.com/horizon/documentation/unity/unity-project-configuration/): in URP l'MSAA va messo a mano a 4x.
- [Meta, l'analisi dell'MSAA](https://developers.meta.com/horizon/documentation/native/android/mobile-msaa-analysis/): non andare oltre l'MSAA 4x. Il tempo della GPU è speso meglio in una risoluzione più alta che in un MSAA più alto.
- [Meta, gli algoritmi che la GPU fa male](https://developers.meta.com/horizon/documentation/unity/gpu-impaired-algorithms/): la GPU del Quest lavora a riquadri, in una memoria piccola e veloce sul chip. Leggere dalla memoria principale è circa dieci volte più lento.
- [Meta, le ottimizzazioni con RenderDoc](https://developers.meta.com/horizon/documentation/unity/po-renderdoc-optimizations-1/): disegnare dritti nell'immagine del visore, senza una copia in mezzo, risparmia da 1 a 1,5 ms fissi.
- [Meta, la direzione artistica](https://developers.meta.com/horizon/documentation/unity/po-art-direction/): il post-processing è quasi sempre da evitare.
- [Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/): evita gli effetti inefficienti, come l'SSAO, il motion blur, la nebbia globale e il parallax mapping. Evita le passate di rendering in eccesso: più di due.
- [Meta, i subpass di Vulkan](https://developers.meta.com/horizon/documentation/unity/vulkan-subpasses/): con Unity 6.3 alcuni effetti si fanno sul riquadro: Channel Mixer, Color Adjustments, Color Curves, Color Lookup, Film Grain, Lift Gamma Gain, Shadows Midtones Highlights, Split Toning, Tonemapping, Vignette e White Balance. Bloom, Chromatic Aberration, Depth of Field, Lens Distortion, Motion Blur e Panini Projection no. La Depth Texture e la Opaque Texture fanno partire una passata di copia.
- [Meta, le impostazioni di OpenXR](https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings/): gli schermi del Quest sono a 8 bit: l'HDR non dà niente.
- [Meta, il multiview](https://developers.meta.com/horizon/documentation/unity/enable-multiview/): col multiview, sulla CPU il thread del rendering manda la metà dei draw call.
- [Meta, il foveated rendering fisso](https://developers.meta.com/horizon/documentation/unity/os-fixed-foveated-rendering/): i riquadri ai bordi dell'immagine si disegnano a una risoluzione più bassa. Col livello basso si guadagna circa il 6,5%, col medio l'11,5%, con l'alto il 21%. Con shader molto semplici, a volte, non si guadagna niente. Il livello si sceglie a vista.
- [Meta, le impostazioni del Quest in OpenXR](https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings-quest/): **Symmetric Projection** di solito fa guadagnare dal 5 al 15% quando sfora la GPU. **Optimize Buffer Discards**, con l'MSAA 4x a 1680 × 1760, risparmia circa 90 MB per ogni immagine dell'occhio, e va acceso in praticamente ogni app per Quest. Le **Multiview Render Regions** di solito fanno guadagnare dal 3 all'8%.
- [Meta, la risoluzione dinamica](https://developers.meta.com/horizon/documentation/unity/dynamic-resolution-unity/): quando la GPU non ce la fa, il sistema prima alza il livello del foveated, e solo dopo abbassa la risoluzione. Quando misuri, la risoluzione dinamica va spenta.
- [Meta, i requisiti dello store](https://developers.meta.com/horizon/resources/vrc-quest-performance-4/): consigliato, non obbligatorio: non scendere sotto l'85% del render scale per la maggior parte dell'esperienza.
- [Meta, gli errori di rendering comuni](https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/): l'**Alpha To Coverage** si vede meglio dell'**Alpha Cutout**.
- [Meta, OVR Metrics Tool](https://developers.meta.com/horizon/documentation/unity/ts-ovrmetricstool/): il preset **Advanced** mostra anche **Foveation level**, **Eye buffer width** ed **Eye buffer height**.

**Le regole di Unity.**
- [Unity, la scala della risoluzione in XR](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/resolution-scaling): in XR, cambiare il render scale rialloca l'immagine dell'occhio. È un'operazione costosa: non farla a ogni frame.
- [Unity, l'antialiasing in URP](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/anti-aliasing): FXAA, SMAA e TAA, gli antialiasing della camera, sono passate a schermo intero. Il TAA non va insieme all'MSAA.
- [Unity, il rendering sul riquadro](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering): ogni texture intermedia aggiunge una passata finale e rompe il disegno a riquadri.
- [Unity, il post-processing in URP](https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing): in VR niente Lens Distortion, Chromatic Aberration e Motion Blur.
- [Unity, i visori autonomi](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization): la Depth Texture e la Opaque Texture fanno una copia in più.
- [Unity, il Render Graph Viewer](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/view): mostra le passate di URP, e si collega anche a una build di sviluppo sul visore.
- [Unity, la compatibilità delle pipeline in XR](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/render-pipeline-compatibility): il Frame Debugger non funziona coi visori Meta.
- [Unity, il rendering stereo single pass](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/stereo-rendering/single-pass-stereo-rendering): il single pass instanced riduce di molto il lavoro della CPU, e un po' quello della GPU.
- [Unity, OpenXR: la configurazione del progetto](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/project-configuration.html): il **Render Mode**.
- [Unity, OpenXR: il foveated rendering](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/foveatedrendering.html): la feature **Foveated Rendering**, e il livello che si cambia da script.
- [Unity, OpenXR: Meta Quest Support](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/metaquest.html): le opzioni di rendering del Quest.
- [Unity, OpenXR: la risoluzione dinamica](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/automaticdynamicresolution.html): **Automatic Viewport Dynamic Resolution** vuole Unity 6.3 o più, URP 17.0.3 o più e Vulkan. **Min Resolution Scalar** non scende davvero sotto 0,5. Con le Multiview Render Regions va su **Final Pass**. Unity consiglia di accendere anche la risoluzione dinamica di URP sulla camera, nella sezione **Output**.
- [Unity, l'On Tile Post Processing](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-post-processing): una renderer feature, **On Tile Post Processing (Untethered XR)**, fa sul riquadro il color grading, la vignetta, il tonemapping, il dithering e la grana. Vuole Vulkan e il **Post-processing** del renderer spento.
- [Unity, l'Universal Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/urp-universal-renderer): se spegni **Post-processing** nel renderer, Unity toglie dalla build le passate, gli shader e le texture del post-processing.

Quanti millisecondi costa ogni effetto? Né Meta né Unity danno un numero per effetto: dipende dalla scena. Lo misuri tu, sul visore. Ne parliamo nella sezione 13.

## 2. Il salotto
**I modelli nuovi.** La prima pagina del tutorial controlla che nel progetto ci siano i modelli del salotto, in `Assets/Demo/Models/Salotto`. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file. Unity Hub deve essere aperto, perché il progetto riscarica i suoi package.

**Il rig del PC.** In aula il visore resta spento fino all'ultima parte. Dal menu **RUFA ▸ Play mode**, se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce. In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.

**L'editor sul PC.** Per ora l'editor resta impostato per il PC. Se l'ultima volta hai fatto una build per il visore, è rimasto su Android: riportalo al PC. Dal menu **File ▸ Build Profiles**, a sinistra scegli **Windows** e premi **Switch Platform**. Unity ci mette qualche minuto. Alla fine del capitolo 4 lo porterai su Android, per la build: lì il cambio è lungo, e lo farai lavorare durante la pausa.

**Apri il salotto.** Il pulsante **Apri il salotto** del tutorial copia il salotto nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 10 - Rendering`, e apre la scena `Salotto`. La copia è tua: puoi cambiarla quanto vuoi, e `git aggiorna` non la tocca. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.

Nella copia ci sono due scene: `Salotto`, che curiamo insieme e dove fai il laboratorio, e `Cameretta`, che curi da solo nella verifica. Accanto alle scene, la cartella `Materiali` tiene i materiali dei modelli e degli schermi, la cartella `Texture` le immagini, la cartella `Laboratorio` il mobile della TV col suo materiale.

**Com'è fatto.** In fondo al salotto c'è il mobile della TV, con la console nella nicchia e la TV grande sopra; accanto la pianta e la finestra con la tapparella. In mezzo il divano, il tavolino col gamepad, la poltrona. A sinistra la consolle antica, il tavolino da parete, con la TV piccola, l'enciclopedia e la lampada; sopra l'orologio, più in là la libreria. Il manifesto del festival è sulla parete della porta: l'ultima cosa che vedi uscendo.

Le cose stanno in poche radici, gli oggetti in cima alla Hierarchy:
- `Stanza`: il pavimento, i muri con la carta da parati, la finestra con la città di notte, e le luci;
- `Arredo`: i mobili e le cose;
- `Laboratorio`: il mobile della TV, per il laboratorio;
- `TV`: la TV grande e la TV piccola, e le due **telecamere** che disegnano quello che mostrano: `Telecamera del gioco` e `Telecamera della stanza`;
- `Il gioco`: sotto il pavimento, la schermata del gioco che la `Telecamera del gioco` riprende;
- `Look`: il look dello studio. Il **Volume**, il componente che tiene gli effetti di post-processing, sta sulla radice stessa, col profilo «Look VHS»;
- `Prove`: il pannello delle prove per il visore. Te lo spiego nella sezione 11;
- `Pipeline del visore`: in Play fa disegnare l'editor con l'asset del visore anche sul PC. Te lo spiego nella sezione 4.

I modelli stanno in `Assets/Demo/Models/Salotto`, e non li tocchi.

**Le camere.** Il salotto ha tre camere fisse. `Camera TV`, sul **Display 2**, guarda la TV grande. `Camera Stanza`, sul **Display 3**, guarda la stanza. `Camera Mobile`, sul **Display 4**, guarda da vicino il mobile della TV, per il laboratorio. Le camere hanno il tag `EditorOnly`: nell'app per il visore non ci sono.
1. Clicca la linguetta **Game**.
2. In alto a sinistra nella Game view apri il menu **Display 1** e scegli **Display 2**. Il **Display 1** è il tuo rig, in Play.
3. Accanto c'è il menu delle proporzioni: scegli **16:9 Aspect**. Così l'inquadratura è la stessa su tutti i PC.
4. Scegli **Display 3**: la stanza.

**Il cartello.** Sul muro c'è il cartello del cliente: il nome della stanza, 90 Hz e 11,1 ms, il tempo che hai per ogni frame.

**Il tuo gioco in TV.** L'anno scorso hai fatto un gioco 2D: oggi va sulla TV grande del salotto. La TV mostra quello che vede una camera puntata su una schermata del gioco, nascosta sotto il pavimento.
1. Trascina un'immagine del tuo gioco, un PNG o un JPG, dall'Esplora file alla cartella `Assets/Progetto`, nella finestra **Project**.
2. Nella Hierarchy apri `Il gioco` e seleziona `Schermata`.
3. In fondo all'Inspector c'è il materiale `Il tuo gioco`: aprilo con la freccia. Trascina la tua immagine sul quadratino accanto a **Base Map**.

Guarda il **Display 2**: la TV mostra il tuo gioco. Se oggi non hai un'immagine, salta questa pagina: in TV resta il gioco del festival.

**Il file delle misure.** Il pulsante del tutorial crea `Consegne/L10/misure.md` e lo apre nel blocco note. Tienilo aperto: ci scrivi i conti, le passate e, sul visore, i tempi. Com'è fatto lo trovi nella sezione 12.

**Le foto del prima.** Due foto, una per pagina del tutorial: la TV grande, con `Camera TV`, e la stanza, con `Camera Stanza`. Finiscono in `Consegne/L10`, accanto al file delle misure: `tv-prima.jpg` e `stanza-prima.jpg`. Alla fine le confronterai con quelle del dopo.

Le foto le fa il PC, ma con le impostazioni del visore: quello che vedi è quello che disegna il visore, senza i ritocchi che il PC si può permettere, come l'occlusione ambientale e l'HDR. Il foveated rendering e l'MSAA del visore, invece, in una foto del PC non si vedono: li vedi solo sul visore.

## 3. Come si misura
**Sul PC non si misura il tempo.** La GPU del PC non è quella del Quest. Sul PC guardi tre cose, che valgono anche per il visore: quante passate fa la GPU, quante camere disegnano la scena, e le impostazioni. Il tempo lo leggi sul visore.

**Il Render Graph Viewer.** URP organizza il lavoro di ogni frame in un elenco di **passate**, il **render graph**. Una passata è un giro della GPU che scrive in un'immagine: disegnare gli oggetti, copiare l'immagine, aggiungere un effetto. Il Render Graph Viewer te le mostra tutte, in ordine ([Unity, il Render Graph Viewer](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/view)).
1. Dal menu in alto apri **Window ▸ Analysis ▸ Render Graph Viewer**. Agganciala accanto alla Game view, così le vedi insieme.
2. Nella Game view scegli il **Display 1**: in Play è il tuo rig.
3. Entra in Play.
4. In alto nel Render Graph Viewer c'è il menu delle camere: scegli `Main Camera`, la camera del tuo rig.
5. Ogni colonna è una passata, col suo nome in alto, da sinistra a destra nell'ordine in cui la GPU le fa. Le righe sono le immagini che le passate leggono e scrivono: per esempio l'immagine della camera e la sua profondità.
6. Esci dal Play.

In questa palestra, in Play, l'oggetto `Pipeline del visore` fa disegnare l'editor con l'asset del visore: le passate che vedi sono quelle del visore, anche sul PC. Sul PC, in Play, Unity tiene solo i livelli della piattaforma dell'editor, e `Mobile` non c'è: `Pipeline del visore` prende il suo asset e lo usa al posto di quello di `PC`, finché esci dal Play.

Due cose in più, per chi vuole leggere meglio. La **barra blu** sotto i nomi unisce le passate che la GPU fa in un giro solo, senza far uscire l'immagine dal riquadro: il riquadro te lo spiego nella sezione 5. E se clicchi una passata, nel pannello a destra, sotto **Attachment Load/Store Actions**, leggi cosa fa con ogni immagine all'inizio e alla fine. **Load** vuol dire che la GPU rilegge l'immagine dalla memoria grande; **Store**, che ce la riscrive: costano. **Clear** e **Don't Care** non leggono e non scrivono niente: sono quasi gratis.

**Le camere nel Render Graph Viewer.** Il menu delle camere elenca tutte le camere che disegnano in quel frame. È il modo più veloce per contarle: lo usi nella sezione 6.

**Sul visore.** Il pannello delle prove, sul polso, e l'**OVR Metrics Tool**, come nella lezione 5. Li trovi nella sezione 11.

## 4. I pixel
**Il frame del visore.** Il Quest 3S ha uno schermo da 1832 × 1920 pixel per occhio ([Meta, il confronto dei visori](https://developers.meta.com/horizon/resources/compare-devices/)). Il visore disegna due immagini, una per occhio, 90 volte al secondo, e a 90 Hz ogni frame ha 11,1 ms. Nella lezione 5 hai visto che il frame si divide fra la CPU, che prepara il lavoro, e la GPU, che disegna i pixel. Oggi parliamo della GPU. Meta lo dice chiaro: più pixel vuol dire più tempo negli shader dei pixel ([Meta, le statistiche di OVR Metrics](https://developers.meta.com/horizon/documentation/unity/ts-ovrstats/)). Lo **shader dei pixel** è il programma che la GPU fa girare per colorare ogni pixel.

**I due asset URP.** Il progetto ha due versioni, il PC e il visore, e ognuna ha il suo **asset URP**: le impostazioni di come Unity disegna. Stanno in `Assets/Settings`: `PC_RPAsset` per il PC, `Mobile_RPAsset` per il visore. Quale si usa lo decidono i **livelli di qualità**.
1. Dal menu in alto apri **Edit ▸ Project Settings** e scegli **Quality**.
2. In alto ci sono i livelli: **Mobile** e **PC**. C'è anche **Demo**, il livello del demo del corso: oggi non ti serve. Ogni piattaforma parte col suo, la casella verde nella sua colonna: sotto il robottino di Android è verde **Mobile**, sotto il monitor del PC è verde **PC**.
3. Clicca **Mobile**: più sotto, **Render Pipeline Asset** è `Mobile_RPAsset`. Il livello **PC** usa `PC_RPAsset`.
4. Prima di chiudere, clicca di nuovo **PC**. Il livello che clicchi è anche quello con cui l'editor disegna fuori dal Play, e sul PC deve restare **PC**.

In Play non devi cambiare niente: in questa palestra ci pensa `Pipeline del visore`, e l'editor disegna con l'asset del visore anche sul PC.

**Il render scale e il conto dei pixel.** Nell'asset URP c'è il **Render Scale**: moltiplica i due lati dell'immagine dell'occhio. Il conto a mano, per un occhio:

1680 × 1760 = **2.956.800 pixel**, a render scale 1,0.

2520 × 2640 = **6.652.800 pixel**, a 1,5 ([Meta, il render scale](https://developers.meta.com/horizon/documentation/unity/os-render-scale/)).

1,5 × 1,5 fa 2,25: i pixel sono più del doppio, e lo shader dei pixel gira più del doppio delle volte. Scrivi i due conti nel file delle misure.

Lo studio l'aveva messo a 1,5, «per stare sicuri». Ma più pixel vuol dire un'immagine più nitida solo fino a un certo punto. Meta: sul 3S, oltre circa 1,09, la nitidezza in più si guadagna solo nei dettagli più piccoli di un pixel dello schermo ([Meta, il render scale](https://developers.meta.com/horizon/documentation/unity/os-render-scale/)). La GPU fa più del doppio del lavoro per una differenza che quasi non si vede. All'ingiù, per lo store, Meta consiglia di non scendere sotto l'85% per la maggior parte dell'esperienza ([Meta, i requisiti dello store](https://developers.meta.com/horizon/resources/vrc-quest-performance-4/)). E Unity avverte: in XR, cambiare il render scale rialloca le immagini degli occhi. È costoso: non va cambiato a ogni frame ([Unity, la scala della risoluzione in XR](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/resolution-scaling)).

**L'MSAA.** Guarda la tapparella, le antenne della TV e i cavi sul **Display 3**. Il bordo di un oggetto cade spesso a metà di un pixel. La GPU però il pixel o lo colora o non lo colora, e il bordo diventa una scaletta. Le righe sottili si spezzano e, quando muovi la testa, tremolano. È l'**aliasing**, lo stesso difetto della lezione 9, ma sui bordi. L'**antialiasing** lo toglie.

L'**MSAA**, il multisample antialiasing, prende più campioni sui bordi dei triangoli: quattro punti per pixel invece di uno, e sui bordi mescola i colori. Lo shader del pixel gira comunque una volta sola. Sul Quest l'MSAA 4x è estremamente economico, e Meta lo raccomanda ([Meta, gli algoritmi che la GPU fa bene](https://developers.meta.com/horizon/documentation/unity/gpu-improved-algorithms/)). In URP va messo a mano a 4x ([Meta, la configurazione del progetto](https://developers.meta.com/horizon/documentation/unity/unity-project-configuration/)). Ma non oltre: il tempo della GPU è speso meglio in una risoluzione più alta che in un MSAA più alto ([Meta, l'analisi dell'MSAA](https://developers.meta.com/horizon/documentation/native/android/mobile-msaa-analysis/)).

Gli antialiasing della camera, **FXAA**, **SMAA** e **TAA**, sono un'altra cosa: passate sull'immagine intera, alla fine. E il TAA non va insieme all'MSAA ([Unity, l'antialiasing in URP](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/anti-aliasing)). Sul visore resta l'MSAA.

**L'asset del visore.** Controllalo voce per voce:
1. Nella finestra **Project** apri `Assets/Settings` e seleziona `Mobile_RPAsset`.
2. Nell'Inspector, nel pannello **Rendering**: **Depth Texture** e **Opaque Texture** spente.
3. Nel pannello **Quality**: **HDR** spento, **Anti Aliasing (MSAA)** su **4x**, **Render Scale** a 1.

L'abbiamo sistemato nella lezione 1, e di solito la pagina del tutorial è già **Fatto**: oggi impari perché ogni voce sta così. Se qualcosa è diverso, rimettilo come qui sopra. Le copie e l'HDR te li spiego nella sezione 5. Quanto costa sbagliarle lo vedi sul visore, con le prove dal polso.

`PC_RPAsset` non toccarlo: è la versione per il PC, che si può permettere l'HDR e l'occlusione ambientale in tempo reale, l'**SSAO** del suo renderer, `PC_Renderer`.

**Il Render Graph Viewer.** Aprilo come nella sezione 3: la Game view sul **Display 1**, il Play, `Main Camera` nel menu delle camere. Guarda le passate: le conti nella sezione 5, prima e dopo la cura.

## 5. Le passate
**La GPU a riquadri.** La GPU del Quest non disegna l'immagine tutta insieme. La divide in **riquadri**, piccoli quadrati di pixel, e li disegna uno alla volta in una memoria piccolissima e velocissima, dentro il chip. Quando un riquadro è finito, lo scrive nella memoria principale, quella di tutto il visore. Leggere dalla memoria principale è circa dieci volte più lento ([Meta, gli algoritmi che la GPU fa male](https://developers.meta.com/horizon/documentation/unity/gpu-impaired-algorithms/)).

Il guaio è un'**immagine intermedia**: un effetto che vuole l'immagine intera, finita, prima di cominciare. La GPU deve scrivere tutti i riquadri nella memoria principale, rileggerli per l'effetto, e alla fine copiare il risultato nell'immagine del visore. Unity lo chiama perdere il disegno a riquadri: ogni texture intermedia aggiunge una passata finale ([Unity, il rendering sul riquadro](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering)). Meta misura quanto costa la sola copia finale: da 1 a 1,5 ms fissi ([Meta, le ottimizzazioni con RenderDoc](https://developers.meta.com/horizon/documentation/unity/po-renderdoc-optimizations-1/)). Su 11,1.

**Il look nel Render Graph Viewer.** Il look dello studio sono effetti sull'immagine finita: il post-processing. Stanno nel Volume della radice `Look`.
1. Seleziona `Look` nella Hierarchy, e guarda nell'Inspector l'elenco degli effetti: **Bloom**, **Chromatic Aberration**, **Lens Distortion**, **Film Grain**, **Vignette**, **Depth Of Field**, **Motion Blur**, **Color Adjustments**.
2. Con la Game view sul **Display 1**, entra in Play, col Render Graph Viewer aperto su `Main Camera`.
3. Conta le passate. Dopo quelle che disegnano la scena ci sono quelle del look: la profondità di campo (`Depth of Field - Bokeh`), il motion blur, il **Bloom** (`Blit Bloom Mipmaps`: una colonna sola, ma dentro sfoca l'immagine a misure sempre più piccole, una dopo l'altra) e `Blit Post Processing`, la passata che mette insieme il resto. Prima ancora c'è una **Copy Depth**: lo sfocato e il motion blur vogliono una copia della profondità, e il look l'ha accesa da solo.
4. Scrivi nel file quante passate conti: è il numero del prima. Esci dal Play.

**Cosa dicono Meta e Unity.**
- [Meta, la direzione artistica](https://developers.meta.com/horizon/documentation/unity/po-art-direction/): su un visore il post-processing va evitato quasi sempre.
- [Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/): niente occlusione ambientale in tempo reale, niente motion blur, niente nebbia sull'immagine intera; e non più di due passate.
- [Unity, il post-processing in URP](https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing): in VR niente Lens Distortion, Chromatic Aberration e Motion Blur. Non costano solo tempo: muovono l'immagine in un modo che l'occhio non si aspetta, e a molti fanno girare la testa.
- [Meta, i subpass di Vulkan](https://developers.meta.com/horizon/documentation/unity/vulkan-subpasses/): con Unity 6.3 i ritocchi del colore, la grana e la vignetta si possono fare sul riquadro. Bloom, Chromatic Aberration, Depth of Field, Lens Distortion, Motion Blur e Panini Projection no.

E lo sfocato della profondità di campo, in un visore, non ha senso: nella vita vera è l'occhio che mette a fuoco quello che guarda, da solo. L'effetto invece sceglie lui cosa è a fuoco, senza sapere dove guardi, e può sfocare proprio quello che stai guardando. Il look dello studio ha quasi tutti gli effetti che non stanno sul riquadro.

**La cura · spegni il look.**
1. Seleziona `Look` nella Hierarchy.
2. Nell'Inspector togli la spunta al componente **Volume**, accanto al suo nome.
3. Guarda il **Display 2** e il **Display 3**: il salotto è più pulito, e i colori sono quelli veri delle cose.

Non cancellare niente: la versione per il PC può volere il look. La pagina del tutorial controlla che la radice `Look` ci sia ancora, e che in `Look` non resti nessun Volume acceso.

In questa palestra il post-processing della camera si accende e si spegne col look. Nel tuo progetto lo trovi sulla camera del rig: **Rendering ▸ Post Processing**.

**Il dopo nel Render Graph Viewer.** Riporta la Game view sul **Display 1**, entra in Play e conta di nuovo le passate di `Main Camera`. Il look è sparito, e con lui la copia della profondità. Al posto di `Blit Post Processing` c'è `Blit Final To Back Buffer`: la copia dell'immagine finita sullo schermo. Scrivi nel file le passate dopo, ed esci dal Play.

**L'HDR.** Con l'**HDR**, high dynamic range, la GPU disegna in un formato con più bit per colore, che tiene anche le luci più forti del bianco. Alla fine il **tonemapping** le riporta dentro lo schermo. Più bit per pixel vuol dire un'immagine più pesante da scrivere e da rileggere. E sul Quest non serve: gli schermi sono a 8 bit per colore, e l'HDR non dà niente ([Meta, le impostazioni di OpenXR](https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings/)). In `Mobile_RPAsset` è spento.

**Le copie.** Due spunte dell'asset URP chiedono una copia a ogni frame:
- **Depth Texture**: una copia della **profondità**, cioè di quanto è lontano ogni pixel. La vogliono certi effetti, come lo sfocato della profondità di campo;
- **Opaque Texture**: una copia dell'immagine dopo gli oggetti opachi. La vogliono gli effetti che deformano quello che sta dietro, come un vetro che piega la luce.

Ogni copia è una passata in più. Unity le elenca fra le cose da spegnere, e Meta scrive che fanno partire una passata di copia ([Unity, i visori autonomi](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization), [Meta, i subpass di Vulkan](https://developers.meta.com/horizon/documentation/unity/vulkan-subpasses/)). In `Mobile_RPAsset` sono spente. Nel tuo progetto accendile solo se un effetto che usi ne ha bisogno davvero.

## 6. Le camere in più
**Le TV vive.** Ogni TV del salotto ha la sua **telecamera**: una camera che disegna dal vivo in un'immagine, una **Render Texture**, e lo schermo della TV mostra quell'immagine. La TV grande mostra il gioco, la TV piccola una telecamera puntata sul divano. Lo schermo non è un oggetto a parte: è un pezzo del modello della TV, col suo materiale.

Ogni telecamera disegna di nuovo una scena intera, a ogni frame: tutto il lavoro della camera del rig, da capo, per un'immagine che si vede in un angolo. Sulla CPU, che prepara i draw call, e sulla GPU, che li disegna.
1. Nella Hierarchy apri `TV` e seleziona `Telecamera del gioco`. Nell'Inspector, sotto **Output**, la **Output Texture** è la sua Render Texture.
2. Con la Game view sul **Display 1**, entra in Play col Render Graph Viewer aperto, e apri il menu delle camere: oltre a `Main Camera` ci sono `Telecamera del gioco` e `Telecamera della stanza`. Tre camere, tre scene a ogni frame.
3. Esci dal Play.

**La cura · l'immagine ferma della TV grande.** Al posto del gioco dal vivo, lo schermo mostra un'immagine ferma presa dalla telecamera, e la telecamera si spegne. Il gioco sullo schermo resta uguale, e non costa più niente.
1. Nella pagina del tutorial premi il pulsante: Unity fa una foto con `Telecamera del gioco` e la salva nella cartella `Texture` della tua copia, col nome `fermo-tv-grande`.
2. Nella finestra **Project**, nella cartella `Materiali` della tua copia, seleziona `Schermo TV grande`: è il materiale dello schermo, dentro la TV.
3. Trascina `fermo-tv-grande`, dalla cartella `Texture`, sul quadratino della **Base Map**, al posto della Render Texture.
4. Nella Hierarchy, sotto `TV`, seleziona `Telecamera del gioco` e togli la spunta al componente **Camera**.

**La cura · la TV piccola.** La TV piccola mostra il divano. Con l'immagine ferma il cliente perde una cosa: chi si siede sul divano non si vede più in TV. A volte la cura cambia quello che vede il cliente: alla fine il curatore dirà se va bene.
1. Premi il pulsante della pagina: la foto di `Telecamera della stanza` va in `Texture`, col nome `fermo-tv-piccola`.
2. In `Materiali` seleziona `Schermo TV piccola` e metti `fermo-tv-piccola` nella **Base Map**.
3. Sotto `TV` seleziona `Telecamera della stanza` e togli la spunta al componente **Camera**.

La pagina del tutorial controlla che sotto `TV` nessuna telecamera sia accesa, e che ogni schermo mostri un'immagine ferma, non una Render Texture.

Uno specchio vivo o un monitor di sorveglianza costano allo stesso modo. Se lo schermo deve proprio muoversi, al posto della camera si usa una texture animata, un **flipbook**: costa quanto un'immagine. Te lo spiego nei trucchi della sezione 9.

## 7. Le impostazioni del visore
Fin qui hai curato il salotto. Le cure di questo capitolo non stanno nella scena: stanno nelle impostazioni del progetto per il visore. Le fai una volta, e da oggi valgono per tutte le tue build per il Quest, anche quella del progetto d'esame. La versione per il PC non le vede.
1. Dal menu in alto apri **Edit ▸ Project Settings** e scegli **XR Plug-in Management ▸ OpenXR**.
2. In alto scegli la linguetta col robottino, **Android**: è il visore. La linguetta col monitor è il PC, con Quest Link, e lì non tocchi niente.

**Single Pass Instanced.** Il visore disegna due immagini, una per occhio. Con **Multi-pass** la CPU prepara la scena due volte, una per occhio, e ogni oggetto costa due **draw call**, i comandi che la CPU manda alla GPU (lezione 7). Con **Single Pass Instanced** la prepara una volta, e la GPU la disegna nei due occhi insieme: metà del lavoro della CPU per i draw call. Meta lo chiama **multiview** e lo raccomanda: sulla CPU, il thread del rendering, la parte del gioco che manda i comandi alla GPU, manda la metà dei draw call ([Meta, il multiview](https://developers.meta.com/horizon/documentation/unity/enable-multiview/)). Unity: molto meno lavoro per la CPU, e un po' meno per la GPU ([Unity, il rendering stereo single pass](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/stereo-rendering/single-pass-stereo-rendering)).

La cura: nella linguetta **Android**, **Render Mode** su **Single Pass Instanced \ Multi-view** ([Unity, OpenXR: la configurazione del progetto](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/project-configuration.html)).

Il render mode non si cambia mentre il gioco gira: per confrontare i due modi servono due build.

**Il foveated rendering.** L'occhio vede nitido solo al centro, e ai bordi delle lenti l'immagine è già un po' sfocata. Il **foveated rendering** ne approfitta: disegna i riquadri ai bordi dell'immagine con meno pixel ([Meta, il foveated rendering fisso](https://developers.meta.com/horizon/documentation/unity/os-fixed-foveated-rendering/)). Sul 3S i bordi sono **fissi**: il centro è quello della lente, non il punto dove guardi, perché il visore non segue lo sguardo.
1. Nella linguetta **Android**, nell'elenco delle feature, metti la spunta a **Foveated Rendering**.
2. Clicca la sua rotellina. Nella finestra, il menu **Foveated Rendering Method** è su **Foveated rendering (SRP API)**, il modo giusto con URP: non cambiarlo.
3. Sopra il menu, **Use Eye Tracking** va spento: il 3S non segue gli occhi. Se ha la spunta, toglila.

La feature accesa non basta: il livello lo sceglie l'app, con uno script ([Unity, OpenXR: il foveated rendering](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/foveatedrendering.html)). Nel nucleo c'è il componente `FoveationLevel`, che lo fa all'avvio.
1. Nella Hierarchy crea un oggetto vuoto: tasto destro ▸ **Create Empty**. Chiamalo `Foveazione`.
2. Nell'Inspector premi **Add Component** e scegli `Foveation Level`.
3. **Level** va da 0, spento, a 1, alto. Lascialo a 1.

Meta dà i guadagni della GPU: circa il 6,5% col livello basso, l'11,5% col medio, il 21% con l'alto. Con shader molto semplici, a volte, non si guadagna niente. Il consiglio di Meta: il livello più alto che ai bordi non disturba la vista ([Meta, le statistiche di OVR Metrics](https://developers.meta.com/horizon/documentation/unity/ts-ovrstats/)). In editor non vedi niente: il foveated lavora solo sul visore. Quando sei sul visore, guarda i bordi senza muovere gli occhi, per esempio la tapparella o una scritta del manifesto. Se a 1 si vedono troppo sgranati, nel tuo progetto scendi.

**Le opzioni del Quest.** Nella linguetta **Android**, accanto a **Meta Quest Support**, clicca la rotellina. Sotto **Rendering Settings** ([Meta, le impostazioni del Quest in OpenXR](https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings-quest/), [Unity, OpenXR: Meta Quest Support](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/metaquest.html)):
1. **Symmetric Projection (Vulkan)** acceso: le due immagini diventano simmetriche, e la GPU lavora meno. Meta: quando sfora la GPU, di solito si guadagna dal 5 al 15%.
2. **Optimize Buffer Discards (Vulkan)** acceso: l'immagine con l'MSAA resta tutta nel riquadro, senza passare dalla memoria principale. Meta: con l'MSAA 4x a 1680 × 1760 risparmia circa 90 MB per ogni immagine dell'occhio, e va acceso in praticamente ogni app per Quest. Nel tuo progetto la spunta c'è già.
3. **Multiview Render Regions Optimizations (Vulkan)** su **Final Pass**: la GPU non disegna gli angoli dell'immagine che le lenti non mostrano. Meta: di solito si guadagna dal 3 all'8%. Vuole il **Multi-view** e la **Symmetric Projection** accesi: per questo viene per ultima. **Final Pass** è anche la scelta che va d'accordo con la risoluzione dinamica, qui sotto.

**La risoluzione dinamica.** Quando la GPU non ce la fa, il visore può abbassare la risoluzione da solo, frame per frame. In OpenXR è la feature **Automatic Viewport Dynamic Resolution**: rimpicciolisce il **viewport**, cioè la parte dell'immagine che la GPU disegna, senza riallocare l'immagine. Per questo costa meno che cambiare il render scale ([Unity, OpenXR: la risoluzione dinamica](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/automaticdynamicresolution.html)). Meta consiglia l'ordine: prima sale il foveated, poi scende la risoluzione ([Meta, la risoluzione dinamica](https://developers.meta.com/horizon/documentation/unity/dynamic-resolution-unity/)).

Meta aggiunge: quando misuri, tienila spenta. Se la GPU fatica, la risoluzione scende, e il tempo della GPU sembra a posto anche quando non lo è. Per questo oggi non la accendi qui: la accendi alla fine, dopo le misure sul visore (sezione 11).

Qualche dettaglio per quando la accenderai. Nella rotellina della feature, **Max Resolution Scalar** è la scala più alta e **Min Resolution Scalar** la più bassa: lasciali come sono. Unity scrive che sotto 0,5 non scende comunque. La feature vuole Unity 6.3, URP 17.0.3 e Vulkan, e il tuo progetto li ha. Unity consiglia di accendere anche la risoluzione dinamica di URP sulla camera, la spunta **Allow Dynamic Resolution** nella sezione **Output**. La camera del tuo rig sta negli esempi di XR Interaction Toolkit e vale per tutte le scene: per ora lasciala com'è.

Le pagine del tutorial controllano il render mode, il foveated col metodo SRP API, il `FoveationLevel` nella scena e le tre opzioni del Quest. Alla fine salva la scena con **Ctrl+S**.

**Le foto del dopo.** Una per pagina, coi pulsanti del tutorial: `tv-dopo.jpg` e `stanza-dopo.jpg`.

**Il curatore.** Il **curatore** è il tuo compagno di banco. Mostragli le foto del prima e del dopo, e chiedigli: il dopo tiene l'aspetto che il cliente voleva, un salotto degli anni '80 coi giochi accesi? Il look del trailer non c'è più. Se al cliente manca, si può rifare con quello che costa poco: il colore cotto nelle texture e nelle luci, un alone dipinto attorno alle cose che brillano. Lo trovi nei trucchi della sezione 9. Scrivi nel file cosa ha risposto.

**Il cambio di piattaforma.** Ultima cosa prima della pausa: l'editor passa ad Android, per la build della fine.
1. Dal menu **File ▸ Build Profiles**, a sinistra scegli **Android**.
2. Premi **Switch Platform**.

La prima volta è lungo: Unity reimporta le texture del progetto per il visore. Fallo partire prima della pausa: lavora mentre sei in pausa e mentre sei in Blender. Non chiudere Unity a metà.

## 8. Il laboratorio: l'ombra cotta del mobile in Blender
Sul **Display 4**, `Camera Mobile` inquadra il mobile della TV. È largo 1,40 m: a sinistra la nicchia per la console, a destra due cassetti, e sopra la TV grande. Sul PC lo studio aveva l'**SSAO**, l'occlusione ambientale in tempo reale: l'ombra morbida dove due superfici si toccano, in fondo alla nicchia, sotto il piano che sporge, nelle fessure dei cassetti. Sul visore l'SSAO non c'è: è una passata sull'immagine intera, e Meta la mette fra le cose da evitare ([Meta, Best practices for VR](https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/)). Il mobile ha perso le sue ombre di contatto, e sembra appiccicato.

La cura si fa una volta sola, nel programma 3D. Blender calcola l'occlusione e la scrive in una texture: si dice che la **cuoce**, col **bake**, come la luce della lezione 8. In Unity la texture va nella casella **Occlusion Map** del materiale del mobile. Sul visore costa una lettura di texture, e niente di più.

**Il prima.** Fai la foto col pulsante del tutorial: `mobile-prima.jpg`.

**In Blender · importa.**
1. Apri Blender e chiudi la finestra di benvenuto con un clic fuori. Porta il mouse sopra la vista 3D, premi **A** per selezionare il cubo, la camera e la luce, poi **X ▸ Delete**.
2. Dal menu **File ▸ Import ▸ FBX (.fbx)**. Nella cartella del tuo progetto apri `sandbox/Assets/Samples/RUFA Core/Lezione 10 - Rendering/Laboratorio`, scegli `mobile.fbx` e premi **Import FBX**.
3. Clicca il mobile: il contorno diventa giallo chiaro, è l'oggetto attivo. I pannelli lavorano solo sull'oggetto attivo.

**In Blender · l'immagine nuova.**
1. In alto passa al workspace **Shading**. Sotto c'è lo **Shader Editor** col materiale `Mobile`; in basso a sinistra l'**Image Editor**, che ti serve alla fine.
2. Col mouse nello Shader Editor premi **Shift+A ▸ Texture ▸ Image Texture** e posa il nodo nel vuoto.
3. Nel nodo premi **New**: **Name** `mobile_ao`, **Width** e **Height** 1024, togli la spunta ad **Alpha**, **OK** ([Blender, le immagini](https://docs.blender.org/manual/en/4.0/editors/image/editing.html)).
4. Non collegare il nodo a niente: è il foglio su cui Blender cuoce l'ombra. Lascialo selezionato, col bordo bianco: Blender cuoce nell'immagine del nodo attivo. Se clicchi un altro nodo, torna a cliccare questo prima del bake.

**In Blender · il bake.**
1. A destra apri le **Render Properties**, l'icona col retro della macchina fotografica. **Render Engine** su **Cycles**, **Device** su **CPU**. Il resto lascialo com'è.
2. Più in basso apri il pannello **Bake** e metti **Bake Type** su **Ambient Occlusion** ([Blender, il bake](https://docs.blender.org/manual/en/4.0/render/cycles/baking.html)).
3. Premi **Bake**. In basso corre una barra: in meno di un minuto ha finito.
4. Nell'Image Editor, in basso a sinistra, scegli `mobile_ao` dal menu delle immagini. Vedi i pezzi del mobile stesi sul quadrato: bianchi dove sono all'aperto, grigi nella nicchia, scuri negli angoli in fondo e nelle fessure dei cassetti.

**In Blender · salva.**
1. Nell'Image Editor apri **Image ▸ Save As**. A destra: **File Format** su **PNG**, **Color** su **RGB**, **Color Depth** su **8** ([Blender, le immagini](https://docs.blender.org/manual/en/4.0/editors/image/editing.html)).
2. Vai nella cartella `Laboratorio` del mobile, chiama il file `mobile_ao.png` e premi **Save As Image**.

Il modello non cambia: niente da esportare.

**In Unity · l'occlusione nel materiale.**
1. Torna in Unity: `mobile_ao` compare da solo nella cartella `Laboratorio`. Se il cambio di piattaforma sta ancora lavorando, aspetta che finisca.
2. Le sue impostazioni lasciale come sono. Nella lezione 9 hai spento **sRGB** sulle mappe dei dati: qui no. Blender l'ha salvata come un colore, in sRGB, e con la spunta **sRGB (Color Texture)** accesa Unity la rilegge com'era.
3. Seleziona il materiale `mobile`, nella cartella `Laboratorio`, e trascina `mobile_ao` sul quadratino di **Occlusion Map**.

La pagina del tutorial controlla che nella **Occlusion Map** del materiale ci sia una texture col chiaro e con lo scuro: un'ombra cotta, non un'immagine tutta bianca o tutta nera.

**Il dopo.** Guarda il **Display 4**: la nicchia ha di nuovo la sua ombra, negli angoli in fondo e sotto il piano, e i cassetti hanno le loro fessure. Fai la foto, `mobile-dopo.jpg`, e scrivi nel file cosa cambia.

L'ombra cotta scurisce solo la luce dell'ambiente, quella che arriva da tutte le parti: dove batte una lampada, resta la lampada. Per questo nel salotto la luce della TV va verso il divano, e il mobile sta nella luce dell'ambiente.

**Se qualcosa va storto.** In Blender ricomincia in un file nuovo: **File ▸ New ▸ General**, e importa di nuovo il mobile. Il modello non l'hai toccato. In Unity, per togliere un'ombra sbagliata, clicca il cerchietto accanto al quadratino della **Occlusion Map** e scegli **None**.

## 9. Trucchi del mestiere
Nel programma 3D, prima di arrivare in Unity, al posto delle passate:
- **L'occlusione cotta.** Nelle texture, come oggi, e nelle lightmap, come nella lezione 8. Meta: cuoci nelle texture più dettagli che puoi ([Meta, Android Development](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/)).
- **L'alone dipinto al posto del Bloom.** Attorno a una lampada o a uno schermo, una superficie con una texture morbida e sfumata: sembra bloom, e non è una passata sull'immagine intera. Occhio alle trasparenze sovrapposte, come nella lezione 7.
- **Il colore cotto.** Il viraggio del look si dipinge nelle texture e si mette nel colore delle luci, invece di correggere l'immagine finita a ogni frame.
- **Il dettaglio nella normal map**, come nella lezione 9, invece di un effetto sull'immagine.

In Unity e sul visore:
- **L'On Tile Post Processing.** Unity 6.3 ha una feature del renderer, **On Tile Post Processing (Untethered XR)**, che fa sul riquadro, senza copie, il color grading, la vignetta, il tonemapping, il dithering e la grana. Vuole Vulkan e il **Post-processing** del renderer spento ([Unity, l'On Tile Post Processing](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-post-processing)). È la strada se il cliente vuole un po' di look sul visore: la grana e la vignetta sì, il bloom e la scia no ([Meta, i subpass di Vulkan](https://developers.meta.com/horizon/documentation/unity/vulkan-subpasses/)).
- **Il Post-processing del renderer.** Ogni asset URP ha il suo renderer: `Mobile_Renderer` per il visore, `PC_Renderer` per il PC. In `Mobile_Renderer` il **Post-processing** si può spegnere del tutto, e il PC tiene il suo: lo stesso Volume fa il look sul PC e niente sul visore. Unity toglie dalla build le passate, gli shader e le texture del post-processing ([Unity, l'Universal Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/urp-universal-renderer)). Nel tuo progetto oggi resta acceso: serve alle prove dal polso.
- **Gli schermi con un'immagine ferma o un flipbook, mai con una camera.** Un **flipbook** è una texture con tanti fotogrammi uno accanto all'altro, mostrati in sequenza: sembra un video, e non disegna nessuna scena. Uno specchio grande e vicino, invece, con una reflection probe, come nella lezione 8.
- **L'MSAA con l'Alpha To Coverage** sui materiali ritagliati, come le foglie o una rete. Col ritaglio normale il buco si decide pixel per pixel, e i bordi restano a scalette anche con l'MSAA. L'**Alpha To Coverage** usa i campioni dell'MSAA anche per i buchi, e i bordi si ammorbidiscono senza costare. Meta: l'Alpha To Coverage si vede meglio dell'Alpha Cutout ([Meta, gli errori di rendering comuni](https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/)).
- **OVR Metrics col preset Advanced.** Fra le statistiche avanzate mostra **Foveation level**, il livello della foveazione contato da 0 a 4, ed **Eye buffer width** ed **Eye buffer height**, la risoluzione dell'immagine dell'occhio ([Meta, OVR Metrics Tool](https://developers.meta.com/horizon/documentation/unity/ts-ovrmetricstool/)). Serve a controllare che le impostazioni arrivino sul visore. Per misurare i tempi resta il preset **Basic**, come nella lezione 5: l'Advanced pesa.
- **Il Render Graph Viewer collegato al visore.** Nella barra in alto della finestra c'è il menu del bersaglio, **Target selection**: di serie è l'editor. Con una build di sviluppo, per esempio **RUFA ▸ Build ▸ Quest (Development, Profiler)**, scegli il visore e guardi le passate vere del Quest ([Unity, il Render Graph Viewer](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/view)).
- **Due build per il render mode.** Multi-pass e single pass non si confrontano in Play: servono due build, uguali in tutto tranne il **Render Mode**.
- **Fuori da oggi.** L'**Application SpaceWarp** di Meta, che fa disegnare al gioco un frame sì e uno no, e inventa quello in mezzo ([Meta, Application SpaceWarp](https://developers.meta.com/horizon/documentation/unity/os-app-spacewarp/)). E i livelli di CPU e GPU, della lezione 5.

## 10. Il giro del curatore
La verifica la fai da solo, nella cameretta del figlio del collezionista. Lo studio l'ha fatta come il salotto, con in più uno sfocato da sogno attorno al monitor.

**La cameretta**, scena `Cameretta`. In fondo la panca bassa con la radio, il monitor e la console; il gamepad per terra; la sedia di scuola troppo vicina allo schermo, la poltrona, la libreria. A sinistra lo specchio e la finestra; il manifesto accanto alla porta. Due cose disegnano dal vivo: il monitor, che mostra il gioco, e lo specchio, che mostra la stanza. Lo specchio è l'unico schermo che è un oggetto a parte, un quadrato col suo materiale.

Il giro, una pagina del tutorial per compito:
1. **Apri la cameretta**, col pulsante del tutorial. Quando Unity chiede se salvare il salotto, rispondi **Save**.
2. La foto del prima, con `Camera Stanza`: `cameretta-prima.jpg`.
3. **Il look.** Sotto `Look` ci sono due Volume: quello di tutta la stanza, sulla radice, e `Sogno`, lo sfocato attorno al monitor. Togli la spunta al componente **Volume** di tutti e due.
4. **Il monitor.** Il pulsante della pagina fa l'immagine ferma con `Telecamera del gioco`: `fermo-monitor`, nella cartella `Texture`.
5. **Lo specchio.** Il pulsante della pagina fa l'immagine ferma con `Telecamera dello specchio`: `fermo-specchio`.
6. **Gli schermi.** Nella cartella `Materiali`: su `Schermo monitor` la **Base Map** diventa `fermo-monitor`, su `Schermo specchio` diventa `fermo-specchio`. Poi, sotto `TV`, togli la spunta al componente **Camera** di `Telecamera del gioco` e di `Telecamera dello specchio`.
7. **La foveazione.** Un oggetto vuoto, `Foveazione`, col componente `Foveation Level`. Le impostazioni di OpenXR le hai già fatte nel salotto: valgono per tutto il progetto. Il componente invece sta nella scena, e va messo di nuovo.
8. **Intatta.** La pagina controlla che sotto `Arredo` niente sia stato spostato o cancellato.
9. Salva con **Ctrl+S**, e fai la foto del dopo: `cameretta-dopo.jpg`.

Ogni pagina del tutorial ha la sua soluzione, se resti bloccato.

**Lo specchio fermo.** Uno specchio fermo non segue i tuoi occhi. Va bene se è piccolo o lontano, o se lo sporchi un po'. Se nel tuo progetto hai uno specchio grande che si guarda da vicino, usa una reflection probe, come nella lezione 8.

**Le regole della cura.** Si spengono i Volume sotto `Look` e le telecamere sotto `TV`, si fanno le immagini ferme coi pulsanti e si mettono nei materiali degli schermi, e si aggiunge il `FoveationLevel`. Non si cancella niente, e in `Arredo` non si sposta niente.

**Il curatore guarda.** Il tuo compagno di banco guarda le due foto della cameretta, prima e dopo: il dopo tiene l'aspetto che voleva il cliente? Se no, ti dice cosa manca, e le risposte stanno nei trucchi della sezione 9. Scrivi nel file cosa ha risposto, nella riga del curatore, accanto alla risposta del salotto. Poi scambiatevi i ruoli.

## 11. Da soli · Il tuo progetto
Ora le misure vere, sul visore, e poi il tuo progetto: la build del salotto, le prove dal polso, la risoluzione dinamica e la tua scena.

**La build del salotto.** Il salotto curato diventa un'app.
1. L'editor è su Android dalla fine del capitolo 4. Se il cambio di piattaforma non ha ancora finito, aspetta.
2. Apri il salotto col pulsante della pagina.
3. Dal menu in alto scegli **RUFA ▸ Build ▸ Scena aperta (APK)** e aspetta la fine della build. Se Unity chiede di salvare la scena, rispondi **Save**: la build legge la scena dal disco. L'app si chiama **RUFA Scena**, e il file va in `Builds/Quest/RUFA_Scena.apk`.
4. Collega il visore col cavo. Nel terminale, dalla cartella `sandbox` della tua copia:

       adb install -r "Builds/Quest/RUFA_Scena.apk"

   `-r` sostituisce la versione che c'è già sul visore. La RUFA Scena sta accanto all'app del tuo progetto, e non la tocca.

**Il pannello delle prove.** È l'oggetto `Prove` del salotto. Sul visore sta sul polso sinistro, e si usa col raggio della mano destra: punti un pulsante e premi il grilletto. Puoi vederlo anche sul PC, in Play, con **F1**: capisci cosa fa ogni pulsante, ma i tempi del PC non contano.

In alto ci sono i frame al secondo e il tempo della GPU, la media dell'ultimo secondo; sotto, la scala e il livello del foveated. Più in basso, un pulsante per ogni scelta dello studio, con scritto **ON** o **OFF**: premuto, la scelta torna accesa; premuto di nuovo, si spegne.

| Prova | Cosa riaccende | Cosa guardi |
|---|---|---|
| Look VHS | il look e il post-processing della camera | il tempo; e com'è il look da dentro il visore |
| TV vive | le telecamere delle TV | il tempo |
| Scala 1,5 | **Render Scale** a 1,5 nell'asset del visore | il tempo, la nitidezza, e un piccolo scatto quando la accendi: Unity rialloca l'immagine |
| MSAA spento | l'MSAA spento | la tapparella, le antenne, i cavi |
| HDR | l'HDR acceso | il tempo: a vista non cambia quasi niente |
| Copie | la Depth Texture e la Opaque Texture accese | il tempo |
| Foveazione spenta | il foveated a 0 | il tempo, e i bordi |

Le prove non cambiano il tuo progetto: quando l'app si chiude, tutto torna com'era. Il render mode non ha una prova: non si cambia mentre il gioco gira.

**Le prove dal polso.** Metti il visore e apri **Libreria ▸ Origini sconosciute ▸ RUFA Scena**.
1. Guarda il divano e la TV grande, e resta fermo. Il tempo della GPU dipende da quello che hai davanti: cambiando punto, cambiano i numeri.
2. Con tutte le prove spente, scrivi nel file il tempo della GPU con tutto curato.
3. Accendi una prova, aspetta due secondi, scrivi il tempo della GPU nella sua riga. Spegnila. Poi la prossima, sempre una alla volta.

Fra una prova e l'altra alza il visore e scrivi il numero nel file. O lavora in coppia: uno prova e legge ad alta voce, l'altro scrive.

Il look dura poco: se ti gira la testa, spegnilo subito. Con la foveazione accesa e spenta, guarda i bordi: è lì che si vede. Se col foveated i bordi ti sembrano troppo sgranati, nel tuo progetto abbassa **Level** del `FoveationLevel`.

Gli FPS restano a 90 finché il tempo della GPU sta sotto gli 11,1 ms: per questo guardi il tempo, non gli FPS. Se al posto del tempo il pannello scrive **n/d**, leggi **App GPU Time** dell'**OVR Metrics Tool**, col preset **Basic**, come nella lezione 5. È in microsecondi: 11.111 µs sono gli 11,1 ms del frame.

**La risoluzione dinamica.** Hai misurato: adesso la risoluzione dinamica si può accendere.
1. **Edit ▸ Project Settings ▸ XR Plug-in Management ▸ OpenXR**, linguetta **Android**.
2. Nell'elenco delle feature metti la spunta ad **Automatic Viewport Dynamic Resolution**.

Vale dalla prossima build. Quando misuri, spegnila.

Chi vuole, dopo, fa una seconda build col **Render Mode** su **Multi-pass**, e confronta il tempo con tutto curato: la risoluzione dinamica va spenta anche per questa misura. Poi rimette **Single Pass Instanced \ Multi-view** e la risoluzione dinamica.

**La tua scena.** Le impostazioni del visore le hai già: il render mode, il foveated, le opzioni del Quest e la risoluzione dinamica valgono per tutte le tue build per il Quest. La versione per il PC non le vede. Resta la tua scena: il pulsante del tutorial la apre. Poi:
- **I Volume.** Se c'è un **Volume** con effetti pesanti, spegnilo per il visore. Per trovarli, nella Hierarchy scrivi `t:Volume` nella casella di ricerca: compaiono tutti i Volume della scena. Se vuoi tenere qualche effetto, tieni solo quelli che stanno sul riquadro, e togli la spunta agli altri: **Bloom**, **Chromatic Aberration**, **Depth Of Field**, **Lens Distortion**, **Motion Blur** e **Panini Projection**. Se il look lo vuoi per la versione del PC, chiamami: c'è il trucco del renderer, nella sezione 9.
- **Le camere vive.** Nessuna camera che disegna in una Render Texture: al suo posto un'immagine ferma, o un flipbook.
- **Il foveated.** Il componente `Foveation Level`, su un oggetto vuoto `Foveazione`: la pagina del tutorial lo controlla.

Se nella tua scena non c'è niente da spegnere, va bene lo stesso: scrivilo nel file, insieme al `FoveationLevel`.

**Le misure e il salvataggio.** Completa il file delle misure: ogni segnaposto tra « » diventa un numero o una frase. A fine lezione chiudi Unity e, nella cartella della tua copia, lancia `git salva "Lezione 10"`.

## 12. La consegna
Tutto in `Consegne/L10/`:
- `misure.md`, dal pulsante del tutorial, senza nessun «da scrivere»;
- le foto del salotto: `tv-prima.jpg`, `tv-dopo.jpg`, `stanza-prima.jpg` e `stanza-dopo.jpg`;
- le foto del laboratorio: `mobile-prima.jpg` e `mobile-dopo.jpg`;
- le foto della cameretta: `cameretta-prima.jpg` e `cameretta-dopo.jpg`.

Le impostazioni del progetto che hai cambiato oggi, il `FoveationLevel` nella tua scena e la tua copia del salotto, con le immagini ferme degli schermi e l'ombra cotta del mobile, stanno nel progetto: le salva `git salva`.

Il file delle misure è fatto così:

```
# Le misure della lezione 10

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. Le foto stanno in questa cartella.

## Il salotto
I pixel di un occhio a render scale 1,0 e a 1,5, il conto a mano: «da scrivere»
Le passate nel Render Graph Viewer prima e dopo la cura: «da scrivere»
Il curatore, il dopo tiene l'aspetto del cliente? «da scrivere»

## Il visore
Il tempo della GPU con tutto curato: «da scrivere»
Look VHS acceso: «da scrivere»
TV vive accese: «da scrivere»
Scala 1,5: «da scrivere»
MSAA spento: «da scrivere»
HDR acceso: «da scrivere»
Copie accese: «da scrivere»
Foveazione spenta: «da scrivere»

## Il laboratorio
Il mobile, cosa cambia con l'ombra cotta: «da scrivere»

## Il tuo progetto
Cosa hai cambiato nella tua scena: «da scrivere»
```

## 13. I budget nella vita vera
- **Il budget è il frame.** A 90 Hz hai 11,1 ms per frame ([Meta, Basic Optimization Workflow](https://developers.meta.com/horizon/documentation/unity/po-perf-opt-mobile/)), per tutto: la scena, la luce, le texture e gli effetti.
- **Nessun numero per effetto.** Meta dà i guadagni delle sue impostazioni: dal 6,5 al 21% per il foveated, dal 5 al 15% per **Symmetric Projection**, dal 3 all'8% per le **Multiview Render Regions**, da 1 a 1,5 ms per un disegno senza copie. Sono intervalli tipici, non promesse: dipendono dalla scena. Quanto costa un look da videocassetta, o una TV viva, non lo scrive nessuno. Lo misuri, sul visore, come oggi.
- **La versione per il PC.** Il trailer e il gioco per il visore sono due versioni. Sul PC il progetto tiene il suo asset, con l'HDR e l'SSAO, e può tenere il look. Sul visore no.
- **Lo studio.** La guida di stile dirà cosa si usa sul visore: per esempio l'MSAA 4x, il foveated al livello scelto con il direttore artistico, niente post-processing fuori dal riquadro, niente camere vive. È un budget come i triangoli, i materiali, le lightmap e le texture.

## 14. Problemi comuni
- **Il primo compito resta Da fare.** I modelli del salotto non ci sono ancora: chiudi Unity, lancia `git aggiorna` un'altra volta e riapri. Unity Hub deve essere aperto.
- **Il salotto non è come lo descrive il tutorial.** Forse la tua copia è più vecchia di quella del corso. Cancella la cartella `Assets/Samples/RUFA Core/Lezione 10 - Rendering` e premi di nuovo **Apri il salotto**. Le cure della scena si perdono; le foto, il file delle misure e le impostazioni del progetto restano.
- **Sul Display 3 la tapparella non fa le scalette.** L'editor disegna col livello **Mobile**, che ha l'MSAA 4x: in **Edit ▸ Project Settings ▸ Quality** clicca di nuovo **PC**.
- **Il Render Graph Viewer è vuoto, o non cambia.** Entra in Play, e nel menu delle camere scegli `Main Camera`. Se in alto è premuto **Pause**, la finestra è ferma: premilo di nuovo.
- **Nel menu delle camere non c'è `Main Camera`.** Non sei in Play, e il rig nasce quando entri in Play. Oppure la Game view mostra un altro display: in Play `Main Camera` disegna sul **Display 1**.
- **Il compito del look resta Da fare.** In `Look` c'è ancora un Volume acceso. Nella cameretta sono due: quello della radice `Look` e quello di `Sogno`.
- **Uno schermo è nero, o mostra un'immagine vecchia.** La telecamera è spenta, ma nella **Base Map** del materiale dello schermo c'è ancora la Render Texture. Trascinaci l'immagine ferma, dalla cartella `Texture`.
- **Il compito degli schermi resta Da fare.** Una telecamera con la Render Texture ha ancora il componente **Camera** acceso, o il materiale di uno schermo ha ancora la Render Texture nella **Base Map**.
- **Non trovi le impostazioni di Android.** In **XR Plug-in Management ▸ OpenXR** ci sono due linguette: quella col monitor, del PC, e quella col robottino. Le cure stanno in quella col robottino.
- **Nella rotellina del foveated il menu dice SRP Foveation.** Sei nella linguetta del PC: la finestra mostra le scelte della linguetta aperta. Torna a quella col robottino.
- **Multiview Render Regions dà un avviso.** Vuole **Single Pass Instanced \ Multi-view** e **Symmetric Projection** accesi prima.
- **Accanto a una feature c'è un triangolo giallo o un punto esclamativo.** È la **Project Validation** di OpenXR: cliccalo e leggi. Se riguarda una feature che hai acceso oggi, premi **Fix**. Se non capisci, chiamami.
- **Il foveated non si vede in editor.** È giusto: lavora solo sul visore. Sul visore guarda i bordi, senza muovere gli occhi.
- **Dopo il single pass un oggetto del tuo progetto si vede con un occhio solo.** Il suo shader non è pronto per il single pass instanced: succede con gli shader vecchi o fatti a mano. Gli shader di URP sono pronti: usa uno di quelli.
- **Il cambio di piattaforma su Android ci mette tanto.** La prima volta Unity reimporta le texture per il visore. Fallo partire prima della pausa, e non chiudere Unity a metà.
- **La build cambia piattaforma e si ferma.** L'editor non era su Android: il menu ha fatto lo **Switch Platform**. Quando ha finito, lancia di nuovo **RUFA ▸ Build ▸ Scena aperta (APK)**.
- **adb non trova il visore, o l'app non compare in Origini sconosciute.** Rileggi la lezione 1: il cavo, `adb devices`, la modalità sviluppatore, e l'output di `adb install`.
- **Sul visore non trovi il pannello.** Guarda il polso sinistro. Se non c'è, la scena della build non era il salotto: apri `Salotto` e rifai la build.
- **Il pannello scrive n/d al posto del tempo della GPU.** Il visore non dà il tempo all'app: leggi **App GPU Time** in OVR Metrics, e dividi per mille. Sono millisecondi.
- **Con una prova accesa gli FPS restano a 90.** La GPU ha ancora margine: guarda il tempo, non gli FPS.
- **I tempi ballano.** Hai cambiato il punto che guardi: misura sempre guardando il divano e la TV grande, da fermo. Oppure la risoluzione dinamica era accesa nella build: Meta la vuole spenta quando misuri.
- **In Blender il bake si ferma con un errore sugli oggetti.** Il mobile non è selezionato: cliccalo nella vista 3D e rifai il bake.
- **In Blender il bake si ferma con un errore sull'immagine.** Il nodo attivo non è quello di `mobile_ao`: cliccalo, col bordo bianco, e rifai il bake.
- **Dopo il bake l'immagine è nera.** Nell'Image Editor scegli `mobile_ao` dal menu delle immagini. Se è già lei, l'ultimo nodo selezionato non era il suo, e Blender ha cotto altrove: clicca il nodo e rifai il bake.
- **In Unity non c'è `mobile_ao`.** Non l'hai salvata, o l'hai salvata in un'altra cartella: in Blender **Image ▸ Save As**, nella cartella `Laboratorio` del mobile. Se il cambio di piattaforma sta lavorando, Unity la importa quando ha finito.
- **L'ombra in Unity è troppo chiara.** Hai spento **sRGB (Color Texture)** su `mobile_ao`: riaccendilo e premi **Apply**.
- **Il compito dell'ombra resta Da fare.** La texture è nella casella sbagliata, o nel materiale di un'altra cosa: deve stare nella **Occlusion Map** del materiale `mobile`, in `Laboratorio`. Oppure nell'immagine l'ombra non c'è: se è tutta nera, il bake non l'ha riempita.
- **L'ombra si vede poco dove batte la luce.** È giusto: l'**Occlusion Map** scurisce la luce dell'ambiente, non quella delle lampade.
- **La foto è nera o vuota.** Premi di nuovo il pulsante: subito dopo aver aperto la scena, la prima foto può uscire senza oggetti.
- **Il compito resta Da fare, e la cura è giusta.** Nella stanza qualcosa è stato spostato, spento o cancellato: annulla con **Ctrl+Z**, o chiamami.

## Fonti
**Meta**
- Meta, il confronto dei visori: lo schermo del Quest 3S, i pixel per grado, 90 e 120 Hz: https://developers.meta.com/horizon/resources/compare-devices/
- Meta, Basic Optimization Workflow: 90 Hz e 11,1 ms: https://developers.meta.com/horizon/documentation/unity/po-perf-opt-mobile/
- Meta, il render scale: l'immagine dell'occhio a 1,0 e a 1,5, il limite di circa 1,09 sul Quest 3S: https://developers.meta.com/horizon/documentation/unity/os-render-scale/
- Meta, le statistiche di OVR Metrics: i pixel e gli shader dei pixel, i livelli del foveated, i compositor layer, il livello scelto a vista: https://developers.meta.com/horizon/documentation/unity/ts-ovrstats/
- Meta, gli algoritmi che la GPU fa bene: l'MSAA 4x: https://developers.meta.com/horizon/documentation/unity/gpu-improved-algorithms/
- Meta, la configurazione del progetto: l'MSAA 4x a mano in URP: https://developers.meta.com/horizon/documentation/unity/unity-project-configuration/
- Meta, l'analisi dell'MSAA: non oltre 4x: https://developers.meta.com/horizon/documentation/native/android/mobile-msaa-analysis/
- Meta, gli algoritmi che la GPU fa male: i riquadri e la memoria principale: https://developers.meta.com/horizon/documentation/unity/gpu-impaired-algorithms/
- Meta, le ottimizzazioni con RenderDoc: il disegno senza copie, da 1 a 1,5 ms: https://developers.meta.com/horizon/documentation/unity/po-renderdoc-optimizations-1/
- Meta, la direzione artistica: il post-processing: https://developers.meta.com/horizon/documentation/unity/po-art-direction/
- Meta, «Best practices for VR»: gli effetti inefficienti e le passate in eccesso: https://developers.meta.com/horizon/documentation/unity/unity-best-practices-intro/
- Meta, i subpass di Vulkan: gli effetti sul riquadro e quelli no, le copie della Depth Texture e della Opaque Texture: https://developers.meta.com/horizon/documentation/unity/vulkan-subpasses/
- Meta, le impostazioni di OpenXR: l'HDR e gli schermi a 8 bit: https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings/
- Meta, il multiview: la metà dei draw call: https://developers.meta.com/horizon/documentation/unity/enable-multiview/
- Meta, il foveated rendering fisso: i riquadri ai bordi, i livelli e i guadagni: https://developers.meta.com/horizon/documentation/unity/os-fixed-foveated-rendering/
- Meta, le impostazioni del Quest in OpenXR: Symmetric Projection, Optimize Buffer Discards, Multiview Render Regions: https://developers.meta.com/horizon/documentation/unity/unity-openxr-settings-quest/
- Meta, la risoluzione dinamica: prima il foveated, poi la risoluzione; spenta quando si misura: https://developers.meta.com/horizon/documentation/unity/dynamic-resolution-unity/
- Meta, i requisiti dello store: l'85% del render scale, consigliato: https://developers.meta.com/horizon/resources/vrc-quest-performance-4/
- Meta, gli errori di rendering comuni: l'Alpha To Coverage: https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/
- Meta, OVR Metrics Tool: il preset Advanced, il livello del foveated e la risoluzione dell'immagine dell'occhio: https://developers.meta.com/horizon/documentation/unity/ts-ovrmetricstool/
- Meta, «Android Development»: i dettagli cotti nelle texture: https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/
- Meta, Application SpaceWarp: https://developers.meta.com/horizon/documentation/unity/os-app-spacewarp/

**Unity**
- Unity 6.3, la scala della risoluzione in XR: il render scale rialloca: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/resolution-scaling
- Unity 6.3, l'antialiasing in URP: FXAA, SMAA, TAA e MSAA: https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/anti-aliasing
- Unity 6.3, il rendering sul riquadro: le texture intermedie: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering
- Unity 6.3, il post-processing in URP: gli effetti da evitare in VR: https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing
- Unity 6.3, i visori autonomi: la Depth Texture e la Opaque Texture: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization
- Unity 6.3, il Render Graph Viewer: https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/view
- Unity 6.3, la compatibilità delle pipeline in XR: il Frame Debugger e i visori Meta: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/render-pipeline-compatibility
- Unity 6.3, il rendering stereo single pass: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/stereo-rendering/single-pass-stereo-rendering
- Unity 6.3, l'On Tile Post Processing: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-post-processing
- Unity 6.3, l'Universal Renderer: il Post-processing del renderer: https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/urp-universal-renderer
- Unity OpenXR 1.18, la configurazione del progetto: il Render Mode: https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/project-configuration.html
- Unity OpenXR 1.18, il foveated rendering: https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/foveatedrendering.html
- Unity OpenXR 1.18, Meta Quest Support: https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/metaquest.html
- Unity OpenXR 1.18, Automatic Viewport Dynamic Resolution: https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/features/automaticdynamicresolution.html

**Blender**
- Blender 4.0, il bake di Cycles (Ambient Occlusion): https://docs.blender.org/manual/en/4.0/render/cycles/baking.html
- Blender 4.0, le immagini nell'editor delle immagini (New, Save As): https://docs.blender.org/manual/en/4.0/editors/image/editing.html
