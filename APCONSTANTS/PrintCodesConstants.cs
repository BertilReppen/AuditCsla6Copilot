//namespace PrintCodes
//{
	// Kodeverk for printing



	// Rapportdefinisjoner
public class PrintCodesConstants
{
	public const int   RAPPORT_kvitteringPasient =1;

	public const int   RAPPORT_bankgiroPasient =2;
	public const int   RAPPORT_postgiroPasient =3;
	public const int   RAPPORT_brilleseddelPasient1 =4;	 // Bare lang avstand
	public const int   RAPPORT_brilleseddelPasient2 =5	; // Bare nær
	public const int   RAPPORT_brilleseddelPasient3 =6;	 // Nær sammen med lang avstand
	public const int   RAPPORT_brilleseddelPasient4 =20;	 // Bare arbeidsavstand
	public const int   RAPPORT_brilleseddelPasient5 =21;	 // arbeidsavstand sammen med lang avstand

	public const int   RAPPORT_BlaResept	   =40;
	public const int   RAPPORT_HvitResept	   =41;
	public const int   RAPPORT_SykeMelding1   =10;
	public const int   RAPPORT_SykeTransport  =13;
	public const int   RAPPORT_Rongten  =14;
	public const int   RAPPORT_Rongten2  =15;
	public const int   RAPPORT_Rongten3  =16;

	public const int   RAPPORT_LAB1 =51;
	public const int   RAPPORT_MIKROBIOLOGI =52;
	public const int   RAPPORT_Histologi =53;

	public const int   RAPPORT_VentInnkallingBrev =60;
	public const int   RAPPORT_TimeKort =61;


	public const int    RAPPORT_LAB_FURST =200;
	public const int    RAPPORT_ULLEVAAL_VANLIGE =201;
	public const int    RAPPORT_ULLEVAAL_MEDIKAMENT =202;
	public const int    RAPPORT_ULLEVAAL_ALLERGI =203;
	public const int    RAPPORT_ULLEVAAL_BLODUTSTRYK =204;

	public const int    RAPPORT_ASKIM_KLIN =250;
	public const int    RAPPORT_TELEMED_KLIN =251;
	public const int    RAPPORT_MIKROBIOLOGI_TROMSO =304;
	public const int    RAPPORT_KLINISK_KJEMISK_TROMSO =305;
	public const int    RAPPORT_KLINISK_KJEMISK_BODO =306;
	public const int    RAPPORT_MIKROBIOLOGI_BODO =307;

    public const int RAPPORT_SykeMeldingAct = 44800;




	// fra dokumentet
	public const int   	  pri_doc_fornavn =1;
	public const int   	  pri_doc_etternavn =2;
	public const int   	  pri_doc_fodselsdato =3;
	public const int   	  pri_doc_konsultdato =4;
	public const int   	  pri_doc_EkstraNotatDato =5;
	public const int   	  pri_doc_pasientnr1 =6;
	public const int   	  pri_doc_personnummer =7;
	public const int   	  pri_doc_pas_adresse =8 ;
	public const int   	  pri_doc_pas_postnummer =9; 
	public const int   	  pri_doc_pas_sted =10 ;
	public const int   	  pri_doc_pas_kommune =11;
	public const int   	  pri_doc_pas_telefon =12;
	public const int   	  pri_doc_pas_fornavn_etternavn =13;
	public const int   	  pri_doc_postnummer_sted =14;
	public const int   	  pri_doc_adresse_postnummer_sted =15;
	public const int   	  doc_pas_etternavn_fornavn =16;
	public const int   	  doc_pas_kjonn =17;

	public const int   	  pri_doc_konsult_egenandel_frikort =20;
	public const int   	  pri_doc_kons_syke_tele =21;
	public const int   	  pri_doc_serskilte_takster =22;
	public const int   	  pri_doc_sum_behandling =23;
	public const int   	  pri_doc_skyss =24;
	public const int   	  pri_doc_reisetillegg =25;
	public const int   	  pri_doc_sum_refusjon =26;
	public const int   	  pri_doc_konsult_egenandel =27;
	public const int   	  pri_doc_tilleggshonorar =28;
	public const int   	  pri_doc_forbruksmateriell =29;
	public const int   	  pri_doc_sum =30;
	public const int     pri_doc_lopenummer_regnskap =31;
	public const int     pri_doc_sum_kr =32;
	public const int     pri_doc_sum_ore =33;

	public const int     pri_pas_diagnose0 =40;
	public const int     pri_pas_diagnosenr0 =41;
	public const int     pri_pas_diagnose1 =42;
	public const int     pri_pas_diagnosenr1 =43;
	public const int     pri_pas_diagnose2 =44;
	public const int     pri_pas_diagnosenr2 =45;

	// Printkoder for brilleseddel

	public const int   bri_AV_R_SPH =201;
	public const int   bri_AV_R_CYL =202;
	public const int   bri_AV_R_AXIS =203;
	public const int   bri_AV_R_PRISME =204;
	public const int   bri_AV_R_BASIS =205;


	public const int   bri_AV_L_SPH =206;
	public const int   bri_AV_L_CYL =207;
	public const int   bri_AV_L_AXIS =208;
	public const int   bri_AV_L_PRISME =209;
	public const int   bri_AV_L_BASIS =210;


	public const int   bri_ARB_R_SPH =211;
	public const int   bri_ARB_R_CYL =212;
	public const int   bri_ARB_R_AXIS =213;
	public const int   bri_ARB_R_PRISME =214;
	public const int   bri_ARB_R_BASIS =215;

	public const int   bri_ARB_L_SPH =216;
	public const int   bri_ARB_L_CYL =217;
	public const int   bri_ARB_L_AXIS =218;
	public const int   bri_ARB_L_PRISME =219;
	public const int   bri_ARB_L_BASIS =220;


	public const int   bri_N_R_SPH =221;
	public const int   bri_N_R_CYL =222;
	public const int   bri_N_R_AXIS =223;
	public const int   bri_N_R_PRISME =224;
	public const int   bri_N_L_BASIS =225;


	public const int   bri_N_L_SPH =226;
	public const int   bri_N_L_CYL =227;
	public const int   bri_N_L_AXIS =228;
	public const int   bri_N_L_PRISME =229;
	public const int   bri_N_R_BASIS =230;




	public const int   bri_AV_PD =231;
	public const int   bri_ARB_PD =232;
	public const int   bri_N_PD =233;

	public const int   bri_KOMMENTAR =234;









    // fra applikasjonen
	public const int   	  pri_applik_bruker_fornavn =100;
	public const int   	  pri_applik_bruker_etternavn =101;
	public const int   	  pri_applik_bruker_adresse =102;
	public const int   	  pri_applik_bruker_postnummer =103;
	public const int   	  pri_applik_bruker_sted =104;
	public const int   	  pri_applik_bruker_telefon =105;
	public const int   	  pri_applik_bruker_tittel =106;
	public const int   	  pri_applik_bruker_personnummer =107;
	public const int   	  pri_applik_bruker_bankgiro =108;
	public const int   	  pri_applik_bruker_postgiro =109;	
	public const int   	  pri_applik_bruker_fornavn_etternavn =110;
	public const int   	  pri_applik_bruker_tittel_fornavn_etternavn =111;
	public const int   	  pri_applik_bruker_postnummer_sted =112;
	public const int   	  pri_applik_bruker_adresse_postnummer_sted =113;
	public const int   	  pri_applik_bruker_m_IdNummer =114;
	public const int   	  pri_applik_bruker_m_Trygdekontor =115;
	public const int   	  pri_applik_bruker_m_Bedrift =116;


	// printkoder for sykemeldingI
    //public const int   syk_Pasient_Yrke =300; 
    //public const int   syk_Merknad =301;
    //public const int   syk_Annen_Grunn =302;
    //public const int   syk_Annen_Lege =303;
    //public const int   syk_Prognose_Ufor_Prosent =304;
    //public const int   syk_Neste_Konroll_Dager =305;
    //public const int   syk_Neste_Kontroll_Uker =306;
    //public const int   syk_Gradvis_Ufor_Prosent =307;
    //public const int   syk_Tilbakedatert_Begrunnelse =308;
    //public const int   syk_CurrArbgiver =309;
    //public const int   syk_DiagnoseEndring =310;
    //public const int   syk_forlengelse =311;
    //public const int   syk_First_Attest =312;

    //public const int   syk_Dato_First_Fraver =313;
    //public const int   syk_Dato_Sendt_Sykemelding =314;
    //public const int   syk_Dato_Prognose_Ufor_Til =315;
    //public const int   syk_Dato_Helt_Arb_Ufor_Fra =316;
    //public const int   syk_Dato_First_Kons =317;
    //public const int   syk_Dato_Tlf_Kons =318;
    //public const int   syk_Dato_Helt_ArbUfor_Til =319;
    //public const int   syk_Dato_Yrkesskade =320;
    //public const int   syk_Dato_NesteKontroll =321;
    //public const int   syk_Dato_Delvis_Ufor_Fra =322;
    //public const int   syk_Dato_Delvis_Ufor_Til =323;
    //public const int   syk_Dato_FriskMedling_Trygd =324;
    //public const int   syk_Dato_Helt_ArbFor_Fra =325;


    //public const int   syk_Nei_kronisk_sykdom =329;
    //public const int   syk_Flere_fraver =330;
    //public const int   syk_Ja_Sykemelding2 =331;
    //public const int   syk_Nei_Sykemelding2 =332;
    //public const int   syk_Ja_Tilbakedatert =333;
    //public const int   syk_Nei_Tilbakedatert =334;
    //public const int   syk_Yrkesskade =335;
    //public const int   syk_Ja_Medisinske_Tiltak =336;
    //public const int   syk_Nei_Medisinske_Tiltak =337;
    //public const int   syk_Ja_Fast_Lege =338;
    //public const int   syk_Nei_Fast_Lege =339;
    //public const int   syk_Ja_Overfort_Annen_Lege =340;
    //public const int   syk_Nei_Overfort_Annen_Lege =341;
    //public const int   syk_Ja_Syk_Vikar =342;
    //public const int   syk_Nei_Syk_Vikar =343;
    //public const int   syk_Ja_flere_ArbeidsGivere =344;
    //public const int   syk_Nei_Arb_Oppgaver =345;
    //public const int   syk_Ja_Arb_Oppgaver =346;
    //public const int   syk_Nei_FlereArb_Givere =347;
    //public const int   syk_Ja_Kronisk_Sykdom =348;
    //public const int   syk_Nei_Flere_Fraver =349;


    //public const int pri_APID = 300;
    //public const int pri_ID_EXTENSION = 301;
    //public const int pri_ID_ROOT = 302;
    //public const int pri_ID_ASSIGNER = 303;
    //public const int pri_ID_2_EXTENSION = 304;
    //public const int pri_ID_2_ROOT = 305;
    //public const int pri_PERIODE_APID = 306;
    //public const int pri_EPISODE_APID = 307;
    //public const int pri_SUBEPISODE_APID = 308;
    //public const int pri_SUBJECT_ROLEID = 309;
    //public const int pri_CLASSCODE_CODE = 310;
    //public const int pri_CLASSCODE_DISPLAYNAME = 311;
    //public const int pri_SYK_PATIENT_PARTIC_ID = 312;
    //public const int pri_SYK_PERFORMER_ROLEID = 313;
    //public const int pri_SYK_PERFORMER_PARTIC_ID = 314;
    //public const int pri_SYK_EMPLOY_ROLEID = 315;
    //public const int pri_SYK_EMPLOY_PARTIC_ID = 316;
    //public const int pri_SYK_FIRMA_ENTITYID = 317;
    //public const int pri_SYK_FIRMANAVN = 318;
    //public const int pri_SYK_FIRMAADRESSE = 319;
    //public const int pri_SYK_FIRMAPOSTNUMMER = 320;
    //public const int pri_SYK_FIRMASTED = 321;
    //public const int pri_SYK_FIRMATELEFON = 322;
    //public const int pri_SYK_FIRMA_ENH_EXTENSION = 323;
    //public const int pri_SYK_0_1_FORESTE_VURDERING = 324;
    //public const int pri_SYK_0_2_PAFOLGENDE_VURDERING = 325;
    //public const int pri_SYK_0_3_ENDRINGER = 326;
    //public const int pri_SYK_0_4_INFORMASJON = 327;
    //public const int pri_SYK_1_1_NAVNPASIENT = 328;
    //public const int pri_SYK_1_2_FODSELSNUMMER = 329;
    //public const int pri_SYK_1_3_ARBEIDSGIVER_NAVN = 330;
    //public const int pri_SYK_1_3_1_LEDER = 331;
    //public const int pri_SYK_1_4_FLERE_FORHOLD_JA = 332;
    //public const int pri_SYK_1_4_FLERE_FORHOLD_NEI = 333;
    //public const int pri_SYK_1_5_1_KJENT = 334;
    //public const int pri_SYK_1_5_1_LEGIM = 335;
    //public const int pri_SYK_1_6_TRYGDEKONTOR = 336;
    //public const int pri_SYK_2_1_YRKE = 337;
    //public const int pri_SYK_2_1_1_ARBEIDSOPPGAVER = 338;
    //public const int pri_SYK_2_2_FOERSTE_FRAVERSDAG = 339;
    //public const int pri_SYK_2_3_FOERSTE_KONSULTASJON = 340;
    //public const int pri_SYK_2_4_TELEFON_KONS_DATO = 341;
    //public const int pri_SYK_2_5_BEHANDLINGSDAGER = 342;
    //public const int pri_SYK_2_6_FRA = 343;
    //public const int pri_SYK_2_6_TIL = 344;
    //public const int pri_SYK_2_7_A_FRA = 345;
    //public const int pri_SYK_2_7_A_TIL = 346;
    //public const int pri_SYK_2_7_1_A_GRAD = 347;
    //public const int pri_SYK_2_7_B_FRA = 348;
    //public const int pri_SYK_2_7_B_TIL = 349;
    //public const int pri_SYK_2_7_1_B_GRAD = 350;
    //public const int pri_SYK_2_8_FRA_AKTIV = 351;
    //public const int pri_SYK_2_8_TIL_AKTIV = 352;
    //public const int pri_SYK_2_9_OMSYN = 353;
    //public const int pri_SYK_2_10_TILRETTELEGGING = 354;
    //public const int pri_SYK_2_11_FRA = 355;
    //public const int pri_SYK_2_11_TIL = 356;
    //public const int pri_SYK_2_11_1_JA = 357;
    //public const int pri_SYK_2_11_1_NEI = 358;
    //public const int pri_SYK_2_12_A_UKE = 359;
    //public const int pri_SYK_2_12_B_UKE = 360;
    //public const int pri_SYK_2_12_C_UKE = 361;
    //public const int pri_SYK_2_12_A_JA = 362;
    //public const int pri_SYK_2_12_A_NEI = 363;
    //public const int pri_SYK_2_12_A_USIKKER = 364;
    //public const int pri_SYK_2_12_B_JA = 365;
    //public const int pri_SYK_2_12_B_NEI = 366;
    //public const int pri_SYK_2_12_B_USIKKER = 367;
    //public const int pri_SYK_2_12_C_JA = 368;
    //public const int pri_SYK_2_12_C_NEI = 369;
    //public const int pri_SYK_2_12_C_USIKKER = 370;
    //public const int pri_SYK_2_13_JA = 371;
    //public const int pri_SYK_2_13_NEI = 372;
    //public const int pri_SYK_2_14_UKE = 373;
    //public const int pri_SYK_2_15_FRISK_MELDING = 374;
    //public const int pri_SYK_2_16_SENDT = 375;
    //public const int pri_SYK_3_1_DIAGNOSE_NO1 = 376;
    //public const int pri_SYK_3_1_DIAGNOSE_NO2 = 377;
    //public const int pri_SYK_3_1_DIAGNOSE_1 = 378;
    //public const int pri_SYK_3_1_DIAGNOSE_2 = 379;
    //public const int pri_SYK_3_1_1_SVANGERSKAP = 380;
    //public const int pri_SYK_3_2_ICD10 = 381;
    //public const int pri_SYK_3_2_ICPC = 382;
    //public const int pri_SYK_3_3_ANNEN_GRUNN = 383;
    //public const int pri_SYK_3_4_1_YRKESYKDOM = 384;
    //public const int pri_SYK_3_4_2_YRKESSKADE = 385;
    //public const int pri_SYK_3_4_2_1_SKADE_DATO = 386;
    //public const int pri_SYK_4_1_JA = 387;
    //public const int pri_SYK_4_1_NEI = 388;
    //public const int pri_SYK_4_2_JA = 389;
    //public const int pri_SYK_4_2_NEI = 390;
    //public const int pri_SYK_4_3_JA = 391;
    //public const int pri_SYK_4_3_NEI = 392;
    //public const int pri_SYK_4_4 = 393;
    //public const int pri_SYK_4_5 = 394;
    //public const int pri_SYK_4_6 = 395;
    //public const int pri_SYK_4_7 = 396;
    //public const int pri_SYK_5_MERKNAD = 397;


    public const int pri_SykemeldingActStart = 44400;
    public const int pri_SykemeldingActEnd = 44562;
    public const int pri_SykemeldingAuthorList = 44400;
    public const int pri_SykemeldingSubjectList = 44401;
    public const int pri_SykemeldingEncounterList = 44402;
    public const int pri_SykemeldingEmploymentList = 44403;
    public const int pri_SykemeldingDiagnoseList = 44404;
    public const int pri_Apid = 44405;
    public const int pri_PeriodeApid = 44406;
    public const int pri_EpisodeApid = 44407;
    public const int pri_SubepisodeApid = 44408;
    public const int pri_SubjectRoleid = 44409;
    public const int pri_ExternalIdExtension = 44410;
    public const int pri_ExternalIdRoot = 44411;
    public const int pri_ExternalIdAssigner = 44412;
    public const int pri_ExternalIdValidTimeLow = 44413;
    public const int pri_ExternalIdValidTimeLowString = 44414;
    public const int pri_ExternalIdValidTimeHigh = 44415;
    public const int pri_ExternalIdValidTimeHighString = 44416;
    public const int pri_ClasscodeCode = 44417;
    public const int pri_ClasscodeDisplayname = 44418;
    public const int pri_MoodcodeCode = 44419;
    public const int pri_MoodcodeDisplayname = 44420;
    public const int pri_CodeCode = 44421;
    public const int pri_CodeDisplayname = 44422;
    public const int pri_CodeCodesys = 44423;
    public const int pri_CodeCodesysname = 44424;
    public const int pri_CodeCodesysver = 44425;
    public const int pri_CodeOrgtext = 44426;
    public const int pri_CodeValueCode = 44427;
    public const int pri_CodeValueDisplayname = 44428;
    public const int pri_CodeValueCodesys = 44429;
    public const int pri_CodeValueCodesysname = 44430;
    public const int pri_CodeValueCodesysver = 44431;
    public const int pri_CodeValueOrgtext = 44432;
    public const int pri_Title = 44433;
    public const int pri_TextText = 44434;
    public const int pri_TextLanguageCode = 44435;
    public const int pri_TextLanguageDisplayname = 44436;
    public const int pri_TextMarkuttypeCode = 44437;
    public const int pri_TextMarkuttypeDisplayname = 44438;
    public const int pri_StatuscodeCode = 44439;
    public const int pri_StatuscodeDisplayname = 44440;
    public const int pri_EffectivetimeTimeLow = 44441;
    public const int pri_EffectivetimeTimeLowString = 44442;
    public const int pri_EffectivetimeTimeHigh = 44443;
    public const int pri_EffectivetimeTimeHighString = 44444;
    public const int pri_ActivitytimeTimeLow = 44445;
    public const int pri_ActivitytimeTimeLowString = 44446;
    public const int pri_ActivitytimeTimeHigh = 44447;
    public const int pri_ActivitytimeTimeHighString = 44448;
    public const int pri_Availabilitytime = 44449;
    public const int pri_AvailabilitytimeString = 44450;
    public const int pri_PrioritycodeCode = 44451;
    public const int pri_PrioritycodeDisplayname = 44452;
    public const int pri_PrioritycodeCodesys = 44453;
    public const int pri_PrioritycodeCodesysname = 44454;
    public const int pri_PrioritycodeCodesysver = 44455;
    public const int pri_PrioritycodeOrgtext = 44456;
    public const int pri_ReasoncodeCode = 44457;
    public const int pri_ReasoncodeDisplayname = 44458;
    public const int pri_ReasoncodeCodesys = 44459;
    public const int pri_ReasoncodeCodesysname = 44460;
    public const int pri_ReasoncodeCodesysver = 44461;
    public const int pri_ReasoncodeOrgtext = 44462;
    public const int pri_IdExtension = 44463;
    public const int pri_IdRoot = 44464;
    public const int pri_IdAssigner = 44465;
    public const int pri_IdValidTimeLow = 44466;
    public const int pri_IdValidTimeLowString = 44467;
    public const int pri_IdValidTimeHigh = 44468;
    public const int pri_IdValidTimeHighString = 44469;
    public const int pri_Id2Extension = 44470;
    public const int pri_Id2Root = 44471;
    public const int pri_Id2Assigner = 44472;
    public const int pri_Id2ValidTimeLow = 44473;
    public const int pri_Id2ValidTimeLowString = 44474;
    public const int pri_Id2ValidTimeHigh = 44475;
    public const int pri_Id2ValidTimeHighString = 44476;
    public const int pri_Syk01ForesteVurdering = 44477;
    public const int pri_Syk02PafolgendeVurdering = 44478;
    public const int pri_Syk04Informasjon = 44479;
    public const int pri_Syk03Endringer = 44480;
    public const int pri_Syk131Leder = 44481;
    public const int pri_Syk14FlereForholdJa = 44482;
    public const int pri_Syk14FlereForholdNei = 44483;
    public const int pri_Syk151Kjent = 44484;
    public const int pri_Syk151Legim = 44485;
    public const int pri_Syk16Trygdekontor = 44486;
    public const int pri_Syk21Yrke = 44487;
    public const int pri_Syk211Arbeidsoppgaver = 44488;
    public const int pri_Syk22FoersteFraversdag = 44489;
    public const int pri_Syk22FoersteFraversdagString = 44490;
    public const int pri_Syk23FoersteKonsultasjon = 44491;
    public const int pri_Syk23FoersteKonsultasjonString = 44492;
    public const int pri_Syk24TelefonKonsDato = 44493;
    public const int pri_Syk24TelefonKonsDatoString = 44494;
    public const int pri_Syk25Behandlingsdager = 44495;
    public const int pri_Syk26Fra = 44496;
    public const int pri_Syk26FraString = 44497;
    public const int pri_Syk26Til = 44498;
    public const int pri_Syk26TilString = 44499;
    public const int pri_Syk27AFra = 44500;
    public const int pri_Syk27AFraString = 44501;
    public const int pri_Syk27ATil = 44502;
    public const int pri_Syk27ATilString = 44503;
    public const int pri_Syk271AGrad = 44504;
    public const int pri_Syk27BFra = 44505;
    public const int pri_Syk27BFraString = 44506;
    public const int pri_Syk27BTil = 44507;
    public const int pri_Syk27BTilString = 44508;
    public const int pri_Syk271BGrad = 44509;
    public const int pri_Syk28FraAktiv = 44510;
    public const int pri_Syk28FraAktivString = 44511;
    public const int pri_Syk28TilAktiv = 44512;
    public const int pri_Syk28TilAktivString = 44513;
    public const int pri_Syk29Omsyn = 44514;
    public const int pri_Syk210Tilrettelegging = 44515;
    public const int pri_Syk211Fra = 44516;
    public const int pri_Syk211FraString = 44517;
    public const int pri_Syk211Til = 44518;
    public const int pri_Syk211TilString = 44519;
    public const int pri_Syk2111Ja = 44520;
    public const int pri_Syk2111Nei = 44521;
    public const int pri_Syk212AUke = 44522;
    public const int pri_Syk212BUke = 44523;
    public const int pri_Syk212CUke = 44524;
    public const int pri_Syk212AJa = 44525;
    public const int pri_Syk212ANei = 44526;
    public const int pri_Syk212AUsikker = 44527;
    public const int pri_Syk212BJa = 44528;
    public const int pri_Syk212BNei = 44529;
    public const int pri_Syk212BUsikker = 44530;
    public const int pri_Syk212CJa = 44531;
    public const int pri_Syk212CNei = 44532;
    public const int pri_Syk212CUsikker = 44533;
    public const int pri_Syk213Ja = 44534;
    public const int pri_Syk213Nei = 44535;
    public const int pri_Syk214Uke = 44536;
    public const int pri_Syk215FriskMelding = 44537;
    public const int pri_Syk215FriskMeldingString = 44538;
    public const int pri_Syk216Sendt = 44539;
    public const int pri_Syk31DiagnoseNo1 = 44540;
    public const int pri_Syk31DiagnoseNo2 = 44541;
    public const int pri_Syk31Diagnose1 = 44542;
    public const int pri_Syk31Diagnose2 = 44543;
    public const int pri_Syk311Svangerskap = 44544;
    public const int pri_Syk32Icd10 = 44545;
    public const int pri_Syk32Icpc = 44546;
    public const int pri_Syk33AnnenGrunn = 44547;
    public const int pri_Syk341Yrkesykdom = 44548;
    public const int pri_Syk342Yrkesskade = 44549;
    public const int pri_Syk3421SkadeDato = 44550;
    public const int pri_Syk3421SkadeDatoString = 44551;
    public const int pri_Syk41Ja = 44552;
    public const int pri_Syk41Nei = 44553;
    public const int pri_Syk42Ja = 44554;
    public const int pri_Syk42Nei = 44555;
    public const int pri_Syk43Ja = 44556;
    public const int pri_Syk43Nei = 44557;
    public const int pri_Syk44 = 44558;
    public const int pri_Syk45 = 44559;
    public const int pri_Syk46 = 44560;
    public const int pri_Syk47 = 44561;
    public const int pri_Syk5Merknad = 44562;

    //


    public const int p_Syk_APID = 5000;
    public const int p_Syk_PERIODE_APID = 5010;
    public const int p_Syk_EPISODE_APID = 5020;
    public const int p_Syk_SUBJECT_ROLEID = 5030;
    public const int p_Syk_LOCATION_ID = 5040;
    public const int p_Syk_AUTHOR_ID = 5050;
    public const int p_Syk_EMPLOYER_ID = 5060;
    public const int p_Syk_CLASSCODE_CODE = 5070;
    public const int p_Syk_MOODCODE_CODE = 5080;
    public const int p_Syk_STATUSCODE_CODE = 5090;
    public const int p_Syk_EFFECTIVETIME_TIME_LOW = 5100;
    public const int p_Syk_EFFECTIVETIME_TIME_HIGH = 5110;
    public const int p_Syk_AVAILABILITYTIME = 5120;
    public const int p_Syk_EMPLOYMENT_ROLE_ID = 5130;
    public const int p_Syk_EMPLOYER_ENTITY_ID = 5140;
    public const int p_Syk_S01_GJELDER_01 = 5150;
    public const int p_Syk_S01_GJELDER_02 = 5152;
    public const int p_Syk_S01_GJELDER_03 = 5153;
    public const int p_Syk_S_14_PATIENTYRKE = 5160;
    public const int p_Syk_S_15_ANTALLTIMERPRUKE = 5170;
    public const int p_Syk_S_15STILLINGSPROSENT = 5180;
    public const int p_Syk_S_17_FLEREARBEIDSFORHOLD = 5190;
    public const int p_Syk_S_18_PERSONENSNAVKONTOR = 5200;
    public const int p_Syk_S_24_SVANGERSKAP = 5210;
    public const int p_Syk_S_25_ANNENLOVFRAVER = 5220;
    public const int p_Syk_S_26_VURDEREYRKESKADE = 5230;
    public const int p_Syk_S_26_EVENTUELLSKADEDATO = 5240;
    public const int p_Syk_S_27_AKTIVITETMULIGFRA = 5250;
    public const int p_Syk_S_28_AKTIVITETIKKEMULIGFRA = 5260;
    public const int p_Syk_S_28_AKTIVITETIKKEMULIGTIL = 5270;
    public const int p_Syk_S_29_ARBEIDSFORETTERPERIODE = 5280;
    public const int p_Syk_S_31_AVENTENDEFRA = 5290;
    public const int p_Syk_S_31_AVENTENDETIL = 5300;
    public const int p_Syk_S_41A_DELVISFRA = 5310;
    public const int p_Syk_S_41A_DELVISTIL = 5320;
    public const int p_Syk_S_41A_DELVISSYKEMELDINGSGRAD = 5330;
    public const int p_Syk_S_41B_DELVISFRA = 5340;
    public const int p_Syk_S_41B_DELVISTIL = 5350;
    public const int p_Syk_S_41B_DELVISSYKEMELDINGSGRAD = 5360;
    public const int p_Syk_S_42_REISETILSKUDDFRA = 5370;
    public const int p_Syk_S_42_REISETILSKUDDTIL = 5380;
    public const int p_Syk_S_43_ENKELTDAGERANTALL = 5390;
    public const int p_Syk_S_43_ENKELTDAGERFRA = 5400;
    public const int p_Syk_S_43_ENKELTDAGERTIL = 5410;
    public const int p_Syk_S_43_ARBEIDSFORETTER = 5420;
    public const int p_Syk_S_44_ARBEIDSFOR = 5430;
    public const int p_Syk_S_5_VEILARBEIDSGIVER = 5440;
    public const int p_Syk_S_51_TILBAKEARBEIDSGIVER = 5450;
    public const int p_Syk_S_6_MELDINGTILNAV = 5460;
    public const int p_Syk_S_61_ERKLERING8UKER = 5470;
    public const int p_Syk_S_62_INFORMASJON = 5480;
    public const int p_Syk_S_63_MOTATTOPP = 5490;
    public const int p_Syk_S_64_DIALOG = 5500;
    public const int p_Syk_S_64_DIALOG2 = 5510;
    public const int p_Syk_S_64_COMMENT = 5520;
    public const int p_Syk_S_72_DOKUMENTERBARKONTAKT = 5530;


	public const int   kReadBrevDatoDD_MM =400;
	public const int   kReadBrevDatoDD_MM_YY =401;
	public const int   kReadBrevDatoYY =402;
	public const int   kBrukerStedBrevDatoDD_MM_YY =403;

	public const int   kPunktBlaaResept =404;


	public const int   syketransport_Behandlingssted  =500;
	public const int   syketransport_Transport_Fra  =501;
	public const int   syketransport_Transport_Til  =502;
	public const int   syketransport_merknad  =503;
	public const int   syketransport_dato  =504;


	public const int   rontgen_undresokelse  =510;

	public const int   mikrobiologi_art =511;

	public const int   histologi_Diagnose =512;
	public const int   histologi_Fiksert =513;
	public const int   histologi_Preparat =514;
	public const int   histologi_onske =515;
	public const int   lab_rekvisisjonID =516;

	// Printkoder foar fragiske objekter
	public const int   gr_LINE			 =1000;
	public const int   gr_RECT          =1001;
	public const int   gr_ELLIPSE       =1002;
	public const int   gr_BLAA_RESEPT   =1004;
	public const int   gr_HVIT_RESEPT   =1005;
	public const int   rongten_Problemstilling =1006;

	public const int   lab_klinikk =1007;

	public const int   merknad_sykemelding =1008;
	public const int   merknad_brilleseddel =1009;

}
//}