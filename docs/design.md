# Zadaća 2

<br />

## 2. Specifikacija dizajna programskog proizvoda

### 2.1. Opis slučajeva korištenja

Glavni Use case dijagram je prikazan na fotografiji ispod. Riječ je o cjelokupnom sustavu interpretiraom slučajevima korištenja na način da se obuhvaćaju svi funkcionalni zahtjevi iz analize i specifikacije zahtjeva, no neki su funkcionalni zahtjevi ukomponirani u jedan use case. Use case dijagram opisuje funkcionalnosti sustava iz perspektive korisnika. Ovdje je opis use case-ova za sustav upravljanja teretanom s jednim administratorom koji koristi aplikaciju "Gym Vertical" za evidenciju dolazaka članova i provjeru njihove članske pretplate. Kod Use case dijagrama postoji use case prijave administratora u sustav gdje su u ukomponirani funkcionalni zahtjevi 2 i 8. Također podrazumijevamo da je administrator prijavljen u sustav kako bi obavljao sve ostale use caseove, budući da nije predviđeno da neovlaštena osoba radi izmijene podataka u aplikaciji. Postoje 2 actora od kojih je jedan administrator te je on jedina osoba koja koristi aplikaciju te ovaj use case opisuje slučajeve korištenja gdje vlasnik teretane prijavljen kao administrator radi izmjene u aplikacije. To je prednost, budući da vlasnik ne mora plaćati radnike da rade kada on nije na smjeni jer u igru ulazi drugi actor koji je čitač kartica i on se nalazi na ualzu u teretanu te očitava korisničke kartice koje su korisnici dobili kada su se registrirali u teretanu. To je jedna velika prednost ovog sustava, budući da vlasnik, ukoliko se za to odluči, može odrediti cijelodnevno radno vrijeme teretane jer će taj čitač kartica očitavati kartice, evidentirati dolaske, provjeravati pretplate te na kraju puštati ljude u teretanu. Actro čitač obrađuje dva funkcionalna zahtjeva u use caseu a to su eidentiranje i očitavanje kartica. Ovdje se koristi extend veza, budući da čitač može očitati karticu te provjeriti pretplatu, no ukoliko pretplata nije aktivna, ne može evidentirat dolazak odnosno evidentiranje proširuje mogućnost očitavanja kartice. Nadalje, što se administratora tj. vlasnika teretane tiče, on je zadužen za nekoliko slučaja. To su Prijava, budući da se u aplikaciju ne može prijaviti nitko drugi osim njega. Dalje postoji mogućnost unosa novog korisnika u aplikaciju. Bitno je napomenuti da tu mogućnost proširuje mogućnost ažuriranje korisnika, odnosno kada unesemo novog korisnika možemo, ali i ne moramo, ažurirati korisnika u aplikaciji. Također funkcije koje su usko povezane uz ažuriranje su postavljanje statusa 'Zlatni član', obnova pretplate te pauziranje pretplate. Ta tri slučaja proširuju ažuriranje odnosno prilikom ažuriranja korisnika možemo, ali i ne moramo iskoristit neke od ovih mogućnosti. Izrada naloga za izradu članske kartice podrazumijeva unos novog korisnika tj. čim se unese novi korisnik izrađuje se nalog za izradu članske kartice, budući da je svakom korisniku potrebna članska kartica kako bi mogao ući u teretanu. Nadalje kako bi podaci bili na sigurnom koristi se vanjska baza podataka sa kojeom je uvijek potrebna stabilna veza kako bi se mogli, ali ne nužno, iskoristi slučajevi izrade backupa te slanja cirkularnih pisama korisnicima za promotivne ponude. Ta dva slučaja proširiju uspostavu veze sa bazom podataka. Na kraju se nalazi slučaj unos novog artikla ili pretplate koji proširuje mogućnost izmijene cijene, budući da dolaze vremena inflacije te se cijene trebaju veoma često koregirati kako bi administrator odnosno vlasnik bio u profitu. Također su tu izrada te ispis statistika te ispis računa kao dva slučaja koja su zasebna te se mogu samostalno pokrenu, bez ikakve ovisnosti o drugim slučajevima.

<br />

![Teretana](https://user-images.githubusercontent.com/126482862/232599057-5fc18734-7ffa-4c8d-a917-29ec66482962.png)

<br />

### 2.2. Specifikacija slučaja korištenja "Postavi status 'Zlatni član' (FZ-5)"

#### 2.2.1. Detaljna specifikacija slučaja korištenja "Postavi status 'Zlatni član' (FZ-5)"

Naziv|Opis
-|-
Naziv| Postavi status 'Zlatni član'
Kratki opis| Riječ je o aktivnosti gdje se uz pomoć aplikacije nagrađuju najaktivniji korisnici teretane te se njima dodjeljuje status 'Zlatni član' i imaju mogućnost odabira određenih pogodnosti sa tim statusom
Sudionici| Administrator(vlasnik teretane)
Okidači| Vlasnik teretane procjenjuje da je korisnik prema statističkim podacima zaslužio status 'Zlatni član'
Preduvjet| Vlasnik je prijavljen kao administrator <br/> Član je zadovoljio sve uvijete aktivnosti
Stanje sustava nakon uspješnog izvršenja| Korisnik dobaija mogućnost odabira pogodnosti te obaviještava administratora o željenoj pogodnosti
Iznimke| Korisnik nije zadovoljio sve uvjete
Stanje sustava nakon pojave iznimke| Status ne biva dodijeljen korisniku
Standardni proces| (1) Vlasnik pristupa pretrazi korisnika <br/> (2) Sustav prikazuje korisnika kojega je vlasnik pretražio <br/> (3) Vlasnik postavlja status pretraženom članu <br> (4) Sustav prikazuje novi status člana <br> (5) Vlasnik bira mogućnost pogodnosti temeljenu na korisnikovoj želji <br> (6) Sustav pohranjuje promijene <br> (7) Vlasnih zatvara formu <br> (8) Sustav gasi sve pozadinske procese
Alternativni proces| Sustav nije pronašao korisnika kojem administrator želi dodijeliti status <br> Prilikom odabira pogodnosti sustav obaviještava administratora da ne može dati pogodnost korisniku koji nema status 'Zlatni član'

#### 2.2.2. Skice ekrana uključenih u slučaj korištenja "Postavi status 'Zlatni član' (FZ-5)"

Na skici je prikazana pretraga korisnika, odnosno upis podataka vezanih za korisnika kojeg želimo pronaći.<br />
![Pretraga_korisnika](https://user-images.githubusercontent.com/126482862/232341511-fbbb55b7-c47d-4071-b593-63b485aa434a.png)

Na skici je prikazan loading screen prilikom pretrage.<br />
![ucitavanje](https://user-images.githubusercontent.com/126482862/232341510-4f518dae-09be-499c-bb0a-7161fb215ddd.png)

Na skici je zaslon kada je korisnik pronađen te administrator dobija uvid u pretražene podatke.<br />
![pronaden_korisnik](https://user-images.githubusercontent.com/126482862/232341508-7681aead-0966-4b3e-bd57-3365c44a689a.png)

Na skici je prikazana mogućnost dodjele statusa 'Zlatni član' koji administrator može dodijeliti korisniku ako je zadovoljio sve uvijete.<br />
![postavi_status](https://user-images.githubusercontent.com/126482862/232341505-5fc5105b-d78a-4226-b1ad-9061524f0698.png)

Na skici je prikazan zaslon kojeg administrator dobije nakon pritiska gumba nastavi te u ovom prozoru bira pogodnosti dodijeljenog statusa.<br />
![pogodnost](https://user-images.githubusercontent.com/126482862/232341504-02ce8411-e065-401a-a653-15c181dfcb39.png)

#### 2.2.3. Dijagram slijeda za "Postavi status 'Zlatni član' (FZ-5)"

Dijagram slijeda za dodjelu zlatnog člana opisuje kako administrator aplikacije dodjeljuje status 'Zlatni član' određenom članu teretane. U dijagramu se prvo prikazuje korak u kojem administrator unosi podatke o korisniku te pritišče gumb pretraži, taj gumb okida formu koja šalje zahtjev za ispis korisnika odnosno kao vrijednost šalje ime i prezime, a vaća objekt korisnik odnosno sve podatke o njemu. U pozadini se uspostavlja veza sa bazom podataka te se između repozitorija i baze podataka šalju potrebne vrijednosti. Kada se iz baze podataka pronađe objekt korisnik on se sprema u repozitori za brži pristup a na formi se prikazuju sve stavke objekta, tj. ime, prezime, adresa, pretplata. Zatim slijedi mogućnost dodjele statusa te ukoliko se administrator odluči za to onda pritišče na kučicu te nastavi kako bi se status pohranio u objektu koji se nalazi na bazi podataka. Kao vrijednost se šalje bool odnosno vrijednost true za polje zlazni član. Promjene se pohranjuju te se ažurira baza podataka na čitaču kartica kako bi korisnik mogao pristupiti sljedeći put kao zlatni član i koristiti svoje pogodnosti. Alternativni događaj je da sustav nije u bazi pronašao korisnika te se poruka gubi, budući da se nema što vratiti za prikaz u formi. Kada se jedan od ta dva događaja izvedu onda forma prebacuje na drugu formu koja je za odabir pogodnosti. Toj drugoj formi se može naknadno pristupit no u cilju je da se korisniku odma dodjeli pogodnost kako bi ju mogao koristiti. Na drugoj formu se postavlja izbornik gdje se izabire pogodnost. Za početak se provjerava je li postoji status zlatni član sa true vrijednošću te je tome alternativni događaj da se ne pronalazi taj status kod korisnika. Razlika između ova dva događaja je taj da se kod statusa true kod zlatnog žlana odabire pogodnost te se vrijednost šalje u bazu podataka te baza kao povratnu informaciju šalje obavijest o uspješnom spremanju podataka. Na kraju kada administrator gasi formu onda se svi pozadinski procesi gase kao što je, na primjer, prekidanje veze sa bazom podataka te čitačem kartica. 
<br />

![Diagram_sljeda_UC1](https://user-images.githubusercontent.com/126482862/232342294-a2ccbb5a-c790-4a87-9748-558b7c9570ee.png)

#### 2.2.4. Dijagram aktivnosti za "Postavi status 'Zlatni član' (FZ-5)"

Dijagram aktivnosti za dodjelu zlatnog člana opisuje kako administrator aplikacije dodjeljuje status 'Zlatni član' određenom članu teretane. U dijagramu se prvo prikazuje početni čvor početak koji predstavlja početak procesa. Nakon toga slijedi čvor pretraga člana u kojem administrator pretražuje korisnika kojemu administrator želi dodijeliti status. Nakon toga slijedi čvor odabir člana u kojem administrator odabire člana kojem želi dodijeliti status te mu adekvatnim selektorom odabire vrijednost true ili false u zavisnosti je li zaista korisnik zaslužio taj status. U sljedećem čvoru provjera statusa sustav provjerava je li član već zlatni član ili ne. Ukoliko član nije zlatni član, proces šalje adekvatnu obavijest te se prebacuje na početni izbornik, budući da korisnik ne zadovoljava uvijete za podgodnosti. Ukoliko postoji status zlatnog člana onda se prikazuje adekvata forma u kojoj se odabire pogodnost te se ona sprema i pohranjuje u bazu te na kraju prilikom gašenja forme se gase i svi pozadinski procesi.

<br />

![UC1_diagram_aktivnosti (1)](https://user-images.githubusercontent.com/126482862/232342724-c13b01d7-3f14-406b-bb52-3a0240de0694.png)

#### 2.2.5. Dijagram klasa za "Postavi status 'Zlatni član' (FZ-5)"

Dijagram klasa za dodjelu zlatnog člana u sustavu za upravljanje teretanom bi uključuje glavnu klasu koja je Gym verical te sadrži atribute za prijavu te operacije koje koristi administrator za prijavu i korištenje aplikacije. Klasa osoba je nasljeđena klasa, a nasljeđuju ju klase korisnik i administrator. Aplikacije koristi bazu podataka zajedo sa svojim operacijama za pretragu i pohranu. Čitač kartice koristi aplikaciju te izrađuje evidenciju temeljnu na klasi korisnička kartica koja sadrži podatke o korisniku te ima operacije za evidenciju temeljenu na datumu i vremenu prislona na čitač kartice. Uz sve to postoji forma za upis pogodnosti i dodjelu ststusa od kojih svaka sadrži svoje gumbe te ne vraća nikakve vrijednosti nego ih mijenjaju odnosno šalju u bazu podataka na pohranu kako bi čitač mogao očitati ažurirane podatke i pravilno pustiti korisnika u teretanu. 

<br />

![UC1_diagram_klasa](https://user-images.githubusercontent.com/126482862/232342959-e29af16f-42fd-4a0e-b9b9-c47dea77d73d.png)

<br />

### 2.3. Specifikacija slučaja korištenja "Izmijeni cijene (FZ-10)"

#### 2.3.1. Detaljna specifikacija slučaja korištenja "Izmijeni cijene (FZ-10)"

Naziv|Opis
-|-
Naziv| Izmijeni cijene
Kratki opis| Mogućnost koja osigurava administratoru da promijeni cijene kako bi izvukao maksimalan profit u odnosu na stanje u državi
Sudionici| Administrator(vlasnik teretane)
Okidači| Vlasnik teretane donosi odluku o potrebnom povećanju/sniženju cijena
Preduvjet| Vlasnik je prijavljen kao administrator <br/> Trenutne cijene ne zadovoljavaju zakon ponude i potražnje
Stanje sustava nakon uspješnog izvršenja| Nove cijene te ažuriran pos aparat za plaćanje karticom
Iznimke| Trenutne cijene zadovoljavaju sve standarde
Stanje sustava nakon pojave iznimke| Sustav ostaje netaknut
Standardni proces| (1) Vlasnik pristupa administratorskom pristupu <br/> (2) Sustav prikazuje sve opcije administratora <br/> (3) Vlasnik pretražuje artikl kojem je potrebna korekcija <br> (4) Sustav prikazuje pretraženi artikl <br> (5) Vlasnik bira artikl te upisuje novu cijenu <br> (6) Sustav pohranjuje promijene <br> (7) Vlasnih zatvara formu <br> (8) Sustav gasi sve pozadinske procese
Alternativni proces| Sustav je dohvatio cijenu traženog artikla no administrator odustaje od izmijene cijene

#### 2.3.2. Skice ekrana uključenih u slučaj korištenja "Izmijeni cijene (FZ-10)"

Na skici je prikazana forma preko koje administrator mijenja cijene artikla/pretplate koju je prtražio.<br />
![pretrazi_artikl_2](https://user-images.githubusercontent.com/126482862/232618046-e49f8ca4-24cc-4f1b-8880-712064597527.png)


Na skici su prikazane informacije koje korisnik dobije o pretraženom artiklu te može nastaviti na izmijenu cijene.<br />
![artikl_pronaden](https://user-images.githubusercontent.com/126482862/232618067-dd568ba2-0167-48e6-8577-1fcc5b89960a.png)


Na skici je prikazana forma u koju administrator mora upisai novu cijenu te pritisnuti ažuriraj kako bi se promjene spremile u bazu podataka.<br />
![azuriraj_cijenu](https://user-images.githubusercontent.com/126482862/232618094-beb689d2-e4e0-4d94-9afd-9789b8155a09.png)

#### 2.3.3. Dijagram slijeda za "Izmijeni cijene (FZ-10)"

Dijagram slijeda za izmjenu cijena u sustavu za upravljanje teretanom uključuje životne linije administratora, forme za izmijenu, cjenika, baze podataka te pos aparata. Administrator se prijavljuje u sustav za upravljanje teretanom te administrator otvara izbornik za upravljanje cijenama. Sustav prikazuje trenutne cijene za članstvo i dodatne usluge na način da forma pošalje upit o sadašnjoj cijene gdje se između forme i baze izvršava uspostava veze, a posrednik je cjenik kao entite, budući da se promjene trebaju spremiti i na bazi i u cjeniku. Kada je cijena dohvaćena, odnosno vaćen integer vrijednosti artikla ili pretplate, administrator odabire koju cijenu sa kojom želi zamijeniti sadašnju. Sustav prikazuje formu za unos nove cijene. Administrator unosi novu cijenu te sustav provjerava valjanost nove cijene u cjeniku te bazi podataka. U međukoraku je prikazan upit o nastavku zamjene ukoliko se administrator odlučio da će ostaviti trenutnu cijenu. Sustav prikazuje potvrdu o uspješnoj izmjeni cijene, administrator završava sesiju i odjavljuje se iz sustava, a pozadinski se procesi gase te se prekida veza sa bazom podataka tek nakon što je uspješno ažuriran pos aparat sa cijenom koja je pohranjena kao nova u bazu podataka.

<br />

![UC2_diagram_sljeda](https://user-images.githubusercontent.com/126482862/232343915-dd1c8d4a-1723-4908-87a1-b5f68fda5e6c.png)

#### 2.3.4. Dijagram aktivnosti za "Izmijeni cijene (FZ-10)"

Dijagram aktivnosti za izmjenu cijena u sustavu za upravljanje teretanom započinje sa korisnikovim upitom o artiklu za pretraživanje. Algoritam je identičan kao kod pretplate korisnika samo se ovdje vraća vrijednost pretplate odnosno artikla, nadalje sustav prikazuje cijene te postavlja jednostavan upit o nastavku. U sljedećoj aktivnosti sustav preuzima odgovor administratora te ukoliko je potvrdan mijenja cijene te pohranjuje u bazu podataka, no ukoliko je odgovor negativan završava se sesija. Ukoliko je sesija poslje ove forme nastavljena znači da je odgovor bio potvrdan te da je potrebno odraditi sve navedene izmijene. Nakon pohrane promjena korisnik zatvara formu te se samim time zatvaraju i svi pozadinski procesi forme.
<br />

![UC2_diagram_aktivnosti](https://user-images.githubusercontent.com/126482862/232343949-de17cf02-38af-4acd-9968-9960675f660b.png)

#### 2.3.5. Dijagram klasa za "Izmijeni cijene (FZ-10)"

Dijagram klasa za izmjenu cijena u sustavu za upravljanje teretanom uključuje klase koje su relevantne za ovu funkciju. Primjerice klasa Gym vertical je preuzeta iz prijašnjeg slučaja korištenja te je usko povezana sa osobom i formama jer ako se obriše klasa Gym vertical onda se briše i administrator koji je nasljedio osobu te sve forme iz aplikacije. Klasa cijena posjeduje atribute vezane uz cijenu i identifikacijski broj akrtikla te su oni usko povezani, budući da ako obrišemo artikal neće postojati ni njegova cijena. Oba dvije klase su povezane sa klasom baza podataka koju ako obrišemo nestat će i artikli pohranjeni u njoj, no ne i pos aparat koji samo uzima atribute od baze podata isto kao i forma za izmijenu koja samo uzima vrijednost cijene te vraća novu vrijednost na pohranu kako bi se sa operacijama iz baze podataka pohranile. Također pos aparat ažurira svoje cijene odgovarajućom funkcijom.

<br />

![UC2_diagram_klasa](https://user-images.githubusercontent.com/126482862/232343964-ff26051d-307e-425c-ae7f-7df5618327c2.png)

<br />

### 2.4. Kompletan dijagram klasa

U kompletan dijagram klasa ulaze sve klase iz prvog use case dijagrama (FZ-10) te iz drugog use case dijagrama (FZ-5). Sve klase su ukomponirane u jedan sustav te su sjedinjene ne način da kojoj su klasi pripadali u svojem detaljnom use case dijagram onda pripadaju i toj klasi u kompletnom dijagramu klasa. Veze između njih su koncipirane na način da se svaka klasa povezuje sa svojim nasljednimkom koji je u velini slučajeva baza podataka ili repozitorij koji generira sve forme. Promjene koje su se dogodile prilikom usklađivanja ovih slučajeva rezultiralo je tako da se forme sve usko vežu uz aplikaciju, budući da se nalaze u njoj a administrator samo koristi te forme zatno nije usko povezan uz njih jer postoji administrator bez formi. Nadalje je povezana evidencija sa korisničkom karticom te ukoliko ne postoji korisnička kartica ne može postojat niti evidencija, a to nije slučaj sa čitačem koji može raditi svoje operacije bez klase evidencija. Također čitač je povezan na bazu podataka za pristup podacima.

<br />

![Diagram_klasa_teretana](https://user-images.githubusercontent.com/126482862/232344304-ceda5a6b-ee4f-4658-b609-6720da7d1aaa.png)

### 2.5. Kompletan model podataka

Što se kompletnog modela podataka tiče, ukomponirane su sve forme zajedno sa korisnicima, administratorom te bazom podataka. Veze su u većini slučajeva 1 na 1 jer je tako najefikasnije te je najlakše za postić prilikom programiranja aplikacije, budući da je vlasniku u cilju da ima što manje funkcije te da su većinom sve funkcije na jednom mjestu. Primjerice više korisnika se nalazi u bazi podataka kojom upravlja jedan administrator, a to je vlasnik teretane. Jedan administrator može koristi više formi jednog tipa, na primjer, više puta može mjenjati cijemu. Jedan artikl ima samo jednu cijenu te se samo jedna cijena može mijenjati u jednoj formi zato se za svaku promjenu pokreće nova forma. Također jedan korisnik ima samo jednu koriničku karticu.

<br />

![Entity Relationship Diagram1](https://user-images.githubusercontent.com/126482862/232344314-ca076822-2c0b-4c67-8309-2705f2dd7310.png)
