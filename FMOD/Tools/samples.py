"""
Shared sample tables for the instrument library (instruments.py) and layer modules.
Each entry: (file under FMOD/ChordPulse/Assets, measured root MIDI, peak short-term RMS dB, attack onset seconds).
Clavi-synth files are mapped to their lowest strong partial. Data only.
"""

# (file, measured root MIDI, peak short-term RMS dB, attack onset s)
ORIGINAL = {
    "Red": [("AT101V_ClassicLead_C4_v100.wav", 60, -11.8, 0.0)],
    "Blue": [("ATMD_LuckyLead_E4_v100.wav", 64, -12.0, 0.0)],
    "Yellow": [("AT101V_PolyPluck_C4_v100.wav", 60, -14.0, 0.0)],
}
MARIMBA = [("Mallets/Marimba_hit_Outrigger_F3_loud_01.wav", 65, -30.7, 0.006),
           ("Mallets/Marimba_hit_Outrigger_C4_loud_01.wav", 72, -33.2, 0.005),
           ("Mallets/Marimba_hit_Outrigger_G4_loud_01.wav", 79, -32.2, 0.005),
           ("Mallets/Marimba_hit_Outrigger_F5_loud_01.wav", 89, -37.7, 0.004)]
VIBES = [("Mallets/Vibes_hard_C3_v3_rr1_Main.wav", 60, -17.4, 0.007),
         ("Mallets/Vibes_hard_E3_v3_rr1_Main.wav", 64, -24.5, 0.007),
         ("Mallets/Vibes_hard_D4_v3_rr1_Main.wav", 74, -18.0, 0.007),
         ("Mallets/Vibes_hard_A4_v3_rr1_Main.wav", 81, -21.0, 0.007),
         ("Mallets/Vibes_hard_C5_v3_rr1_Main.wav", 84, -17.4, 0.006)]
GLOCK = [("Mallets/glock_medium_G4.wav", 79, -40.9, 0.007), ("Mallets/glock_medium_C5.wav", 84, -40.8, 0.007),
         ("Mallets/glock_medium_G5.wav", 91, -40.9, 0.007), ("Mallets/glock_medium_C6.wav", 96, -41.7, 0.007)]
BRASS = [("Synth/AT700_BrassStab_Bb3_v100.wav", 58, -9.1, 0.008), ("Synth/AT700_BrassStab_F4_v100.wav", 65, -10.5, 0.009)]
GUITAR = [("Guitar/Thrum_CleanNote_E3_v100.wav", 52, -11.0, 0.025), ("Guitar/Thrum_CleanNote_G4_v100.wav", 55, -14.1, 0.025),
          ("Guitar/Thrum_CleanNote_A3_v100.wav", 57, -14.2, 0.025), ("Guitar/Thrum_CleanNote_D4_v100.wav", 62, -16.6, 0.025)]
# Clavi-synth: weak fundamental, so files are mapped to their lowest strong partial (C2 file -> C4, and so on).
CLAV = [("FMKeys/Clavisynth_C2_vl3.wav", 60, -22.6, 0.007), ("FMKeys/Clavisynth_C3_vl3.wav", 72, -23.2, 0.003),
        ("FMKeys/Clavisynth_C4_vl3.wav", 84, -25.1, 0.002)]
GLASS = [("Synth/ATFS1_GlassMarimba_C4_v100.wav", 60, -13.7, 0.001), ("Synth/ATFS1_GlassMarimba_G4_v100.wav", 67, -13.2, 0.0),
         ("Synth/ATFS1_GlassMarimba_C5_v100.wav", 72, -13.3, 0.0)]
HARP = [("Mallets/KSHarp_D4_mf.wav", 62, -31.6, 0.026), ("Mallets/KSHarp_F4_mf.wav", 65, -28.9, 0.015),
        ("Mallets/KSHarp_A4_mf.wav", 69, -30.8, 0.021), ("Mallets/KSHarp_C5_mf.wav", 72, -32.0, 0.026),
        ("Mallets/KSHarp_E5_mf.wav", 76, -29.7, 0.025)]
BELLS = [("Synth/ATFS1_FormantBells_C5_v100.wav", 72, -9.2, 0.001), ("Synth/ATFS1_FormantBells_G5_v100.wav", 79, -9.0, 0.0)]
BASS = [("AT101V_101Bass_C2_v100.wav", 36, -15.6, 0.001)]
SUB = [("SynthBass/DeviceNTI_SineSub_C2_v100.wav", 36, -9.8, 0.0)]

# --- background bed layers (pattern_bed.py). RMS values are the ones the old bed_*.py generators used (the timeline
# notes' volumes were computed from them, so keeping them keeps the level); where a generator set the note volume
# directly (bass, pluck, combo pad) the RMS is measured. Onsets measured with measure_sample.py (Task 9), except where
# a generator table already had one (strings, sine sub, acid).
PLUCK = [("AT101V_PolyPluck_C4_v100.wav", 60, -15.6, 0.001)]                    # bed_variation (volume direct)
GLASS_PAD = [("Synth/AT20V_GlassPad_A3_v90.wav", 57, -11.2, 0.116)]            # bed_combo (volume direct)
STRINGS = [("Synth/AT700_EnsembleStrings_A2_v90.wav", 45, -9.2, 0.072)]        # bed_tension
SINE_SUB = [("SynthBass/DeviceNTI_SineSub_F1_v100.wav", 29, -9.2, 0.0),         # bed_tension / bed_style
            ("SynthBass/DeviceNTI_SineSub_C2_v100.wav", 36, -9.8, 0.0)]
ACID = [("SynthBass/AT303_Squelch_A1_v127.wav", 33, -16.8, 0.001),              # bed_tension
        ("SynthBass/AT303_Squelch_C2_v127.wav", 36, -15.9, 0.001),
        ("SynthBass/AT303_Squelch_E2_v127.wav", 40, -15.7, 0.001),
        ("SynthBass/AT303_Squelch_A2_v127.wav", 45, -15.1, 0.001)]
RUBBER = [("SynthBass/AT303_Pocket_G1_v100.wav", 31, -24.8, 0.001),             # bed_style (funk bass)
          ("SynthBass/AT303_RubberRoot_A1_v100.wav", 33, -24.0, 0.001),
          ("SynthBass/AT303_Pocket_D2_v100.wav", 38, -13.8, 0.001),
          ("SynthBass/AT303_RubberRoot_E2_v100.wav", 40, -15.8, 0.001)]
# bed_style's funk keys use only the C3 file, mapped to C5 (it sounds strongest from C5 up).
CLAV_HIGH = [("FMKeys/Clavisynth_C3_vl3.wav", 72, -23.2, 0.003)]
CHOIR = [("Synth/ATFS1_VowelChoir_C3_v90.wav", 48, -14.0, 0.065),               # bed_style
         ("Synth/ATFS1_VowelChoir_G3_v90.wav", 55, -11.3, 0.062),
         ("Synth/ATFS1_VowelChoir_C4_v90.wav", 60, -11.8, 0.071)]

# --- drum kit (pattern_drums.py): one instrument, Note = percussion number (General MIDI drum map), every sound at
# pitch 0 (root = its number). RMS as bed_style.PERC used (the kick measured the same way); onsets measured with
# measure_sample.py (Task 12).
KICK, SNARE, CLAP, CLOSED_HAT, OPEN_HAT = 36, 38, 39, 42, 46
COWBELL, BONGO_HI, BONGO_LO, CONGA_SLAP, CONGA, CLAVES, SHAKER = 56, 60, 61, 62, 63, 75, 82
PERC = [("Pallor_Kick_Synthpop_v115.wav", KICK, -11.8, 0.0),
        ("Pallor_Snare_Synthpop_v115.wav", SNARE, -14.8, 0.0),
        ("Pallor_Clap_Synthpop_v110.wav", CLAP, -15.9, 0.0),
        ("Pallor_ClosedHat_Synthpop_v110.wav", CLOSED_HAT, -28.5, 0.0),
        ("Pallor_OpenHat_Synthpop_v110.wav", OPEN_HAT, -19.0, 0.0),
        ("WorldPerc/Cowbell2_Normal_v3_rr1_Mid.wav", COWBELL, -21.8, 0.01),
        ("WorldPerc/BongoH_Hit1_v3_rr1_Mid.wav", BONGO_HI, -27.5, 0.009),
        ("WorldPerc/BongoL_Hit1_v3_rr1_Mid.wav", BONGO_LO, -26.2, 0.011),
        ("WorldPerc/Quinto_HitN_v3_rr1_Sum.wav", CONGA_SLAP, -26.0, 0.001),
        ("WorldPerc/Conga_HitN_v3_rr1_Sum.wav", CONGA, -28.5, 0.001),
        ("WorldPerc/Claves1_Hit_v3_rr1_Mid.wav", CLAVES, -38.8, 0.009),
        ("Pallor_Shaker_Synthpop_v110.wav", SHAKER, -21.6, 0.0)]


# --- feature loops (pattern_feature.py; the tables of the old feature_loops.py). VSCO 2 CE / VCSL (CC0) and AT / Thrum packs
# (FMOD/ChordPulse/SOURCES_AND_LICENSES.txt); no new files. VSCO trumpet, flute, marimba, xylophone and glockenspiel
# file names are one octave below the measured pitch, so the roots are measured notes. A fifth column, audible seconds
# (at the sample's own pitch), sets how long a struck / staccato note rings (pattern_feature.py: HoldSeconds).
# (file, measured root MIDI, peak short-term RMS dB, attack onset s, audible s)
TRUMPET = [("Brass/Sum_SHTrumpet_stac_C3_v3_rr1.wav", 60, -33.0, 0.004, 0.50),
           ("Brass/Sum_SHTrumpet_stac_F3_v3_rr1.wav", 65, -36.1, 0.004, 0.40),
           ("Brass/Sum_SHTrumpet_stac_A#3_v3_rr1.wav", 70, -26.8, 0.005, 0.41),
           ("Brass/Sum_SHTrumpet_stac_D4_v3_rr1.wav", 74, -21.5, 0.005, 0.40),
           ("Brass/Sum_SHTrumpet_stac_F4_v3_rr1.wav", 77, -20.6, 0.003, 0.38)]
TRUMPET_SUSTAIN = [("Brass/Sum_SHTrumpet_sus_C3_v3_rr1.wav", 60, -21.9, 0.010, 6.0)]
# Whistle = flute played high with the air filtered off (the Feature/Whistle sub-bus EQ).
WHISTLE = [("Woodwinds/LDFlute_stac_C5_v3_rr1.wav", 84, -27.9, 0.015, 0.24),
           ("Woodwinds/LDFlute_stac_E5_v3_rr1.wav", 88, -26.9, 0.020, 0.24),
           ("Woodwinds/LDFlute_stac_A5_v3_rr1.wav", 93, -22.6, 0.018, 0.26)]
FEATURE_MARIMBA = [("Mallets/Marimba_hit_Outrigger_F3_loud_01.wav", 65, -30.7, 0.006, 1.69),
                   ("Mallets/Marimba_hit_Outrigger_C4_loud_01.wav", 72, -33.2, 0.005, 1.02),
                   ("Mallets/Marimba_hit_Outrigger_G4_loud_01.wav", 79, -32.2, 0.005, 0.65),
                   ("Mallets/Marimba_hit_Outrigger_F5_loud_01.wav", 89, -37.7, 0.004, 0.46),
                   ("Mallets/Marimba_hit_Outrigger_C6_loud_01.wav", 96, -36.3, 0.003, 0.31)]
XYLO = [("Mallets/Xylo_Medium_G4_ff_01_far.wav", 79, -18.0, 0.003, 0.83),
        ("Mallets/Xylo_Medium_C5_ff_01_far.wav", 84, -18.3, 0.003, 0.59),
        ("Mallets/Xylo_Medium_G5_ff_01_far.wav", 91, -20.7, 0.003, 0.34),
        ("Mallets/Xylo_Medium_C6_ff_01_far.wav", 96, -21.7, 0.002, 0.30)]
FEATURE_GLOCK = [s + (a,) for s, a in zip(GLOCK, (3.03, 3.60, 1.94, 1.81))]
SCREAM_LEAD = [("Synth/AT20V_ScreamLead_A3_v105.wav", 57, -8.4, 0.001, 1.44),
               ("Synth/AT20V_ScreamLead_E4_v105.wav", 64, -8.2, 0.001, 1.44),
               ("Synth/AT20V_ScreamLead_A4_v105.wav", 69, -8.1, 0.001, 1.41)]
POWER_CHORD = [("Guitar/Thrum_PowerChordE5_E2B2E3_v100.wav", 40, -13.1, 0.001, 2.22)]
# Feature percussion: one instrument, Note = General MIDI percussion number (the muted cowbell, which GM lacks, takes
# 55), every sound at pitch 0. The old loops named the sounds; pattern_feature.PERC maps the names to these numbers.
FEATURE_PERC = [("WorldPerc/Cowbell2_Normal_v3_rr1_Mid.wav", 56, -21.8, 0.010, 0.24),
                ("WorldPerc/Cowbell1_Muted_v3_rr1_Mid.wav", 55, -29.2, 0.009, 0.25),
                ("WorldPerc/Agogo_High_v3_rr1_Mid.wav", 67, -40.5, 0.009, 0.25),
                ("WorldPerc/Agogo_Low_v2_rr1_Mid.wav", 68, -44.6, 0.009, 0.76),
                ("WorldPerc/Claves1_Hit_v3_rr1_Mid.wav", 75, -38.8, 0.009, 0.26),
                ("WorldPerc/BongoH_Hit1_v3_rr1_Mid.wav", 60, -27.5, 0.009, 0.32),
                ("WorldPerc/BongoL_Hit1_v3_rr1_Mid.wav", 61, -26.2, 0.011, 0.35),
                ("WorldPerc/Conga_HitN_v3_rr1_Sum.wav", 63, -28.5, 0.001, 0.48),
                ("WorldPerc/Quinto_HitN_v3_rr1_Sum.wav", 62, -26.0, 0.001, 0.33),
                ("WorldPerc/Tumba_HitFM_v3_rr1_Sum.wav", 64, -32.6, 0.001, 0.32),
                ("WorldPerc/Guiro_Fast_rr1_Mid.wav", 73, -50.6, 0.009, 0.39),
                # 2026-11-27 guest loops 19+: sparkle and toy percussion (numbers past GM where GM has no such sound)
                ("Sparkle/Tamb1_Hit_v2_rr1_Mid.wav", 54, -35.5, 0.012, 0.31),
                ("Sparkle/Sleighbells_Hit_rr1_Mid.wav", 83, -40.6, 0.009, 0.63),
                ("Sparkle/Triangle1_Hit_v2_rr1_Mid.wav", 81, -45.7, 0.009, 1.90),
                ("Sparkle/Triangle1_hitFM_v2_rr1_Mid.wav", 80, -49.1, 0.009, 0.22),
                ("Quirky/wood_click_ff.wav", 76, -28.7, 0.020, 0.20),
                ("Quirky/LogDrumHi_MedM_v3_rr1_Sum.wav", 77, -27.7, 0.000, 0.54),
                ("Quirky/LogDrumLo_MedM_v3_rr1_Sum.wav", 45, -30.7, 0.001, 0.36),
                ("Quirky/slapstick_rr1.wav", 84, -28.0, 0.007, 0.17),
                ("Quirky/Main_SirenWhistle-005.wav", 71, -38.0, 0.012, 0.52),
                ("Quirky/Main_SirenWhistle-002.wav", 72, -39.4, 0.008, 1.92),
                ("Quirky/Anvil_Hit2_v3_rr1_Mid.wav", 86, -24.6, 0.010, 0.41),
                # 2026-11-29 wave 1 loops: western / shimmer percussion
                ("Quirky/BrakeDrum1_Hammer_v3_rr1_Mid.wav", 53, -24.7, 0.010, 0.35),
                ("Quirky/Ratchet1_Crank_rr1_Mid.wav", 58, -41.7, 0.012, 0.23),
                ("Quirky/flexatone1.wav", 85, -41.4, 0.037, 3.39),
                ("Quirky/Didgeridoo1_Bark1_Main_rr3.wav", 87, -18.2, 0.003, 0.25),
                ("Quirky/Didgeridoo1_BarkDown2_Main.wav", 88, -29.6, 0.002, 1.87),
                ("Quirky/Main_TrainMed_Short-001.wav", 78, -37.4, 0.033, 0.41),
                ("Sparkle/HB_1.wav", 89, -35.8, 0.003, 0.95),
                ("Sparkle/HB_2.wav", 90, -38.3, 0.003, 0.45),
                ("Sparkle/Tamb1_Roll_v3_rr1_Mid.wav", 91, -37.5, 0.012, 8.25),
                ("Sparkle/sleighbell1_shake1.wav", 92, -42.4, 0.047, 5.05),
                # round-robin partners (pattern_feature.ROUND_ROBIN): a second take of the busiest hits
                ("WorldPerc/Cowbell1_Hit_v4_rr1_Mid.wav", 94, -27.0, 0.012, 0.25),
                ("WorldPerc/Claves2_Hit_v3_rr1_Mid.wav", 95, -41.9, 0.009, 0.29),
                ("WorldPerc/Conga_HitFM_v2_rr1_Sum.wav", 96, -23.8, 0.001, 0.34)]

# --- guest loops 19+ (2026-11-27): instruments that were unused candidates in SampleLibrary/ (sources in
# sample-manifest.json). Roots measured (YIN + FFT cross-check; VSCO / DC / BrettTenor / MOHorn / tenortbn / mbira files
# sound an octave above their names), RMS / onset with measure_sample.py, audible s = last 150 ms window within 30 dB of
# the peak.
SAX = [("Woodwinds/BrettTenor_Staccato_Main_C3_vl1_rr4.wav", 60, -33.2, 0.030, 0.26),
       ("Woodwinds/BrettTenor_Staccato_Main_E3_vl1_rr4.wav", 64, -25.1, 0.017, 0.28),
       ("Woodwinds/BrettTenor_Staccato_Main_A#3_vl1_rr3.wav", 70, -33.2, 0.014, 0.30),
       ("Woodwinds/BrettTenor_Staccato_Main_C4_vl1_rr7.wav", 72, -34.5, 0.009, 0.28),
       ("Woodwinds/BrettTenor_Staccato_Main_E4_vl1_rr1.wav", 76, -27.1, 0.006, 0.28),
       ("Woodwinds/BrettTenor_Staccato_Main_A4_vl1_rr5.wav", 81, -29.4, 0.004, 0.27)]
CLARINET = [("Woodwinds/DCClar_stac_D3_v3_rr1_sum.wav", 62, -21.9, 0.025, 0.19),
            ("Woodwinds/DCClar_stac_F3_v3_rr1_sum.wav", 65, -23.7, 0.015, 0.23),
            ("Woodwinds/DCClar_stac_A#3_v3_rr1_sum.wav", 70, -19.3, 0.018, 0.23),
            ("Woodwinds/DCClar_stac_D4_v3_rr1_sum.wav", 74, -21.5, 0.020, 0.25),
            ("Woodwinds/DCClar_stac_F4_v3_rr1_sum.wav", 77, -21.2, 0.017, 0.24)]
FLUTE = [("Woodwinds/LDFlute_stac_C4_v3_rr1.wav", 72, -34.0, 0.022, 0.27),
         ("Woodwinds/LDFlute_stac_E4_v3_rr1.wav", 76, -32.9, 0.051, 0.33),
         ("Woodwinds/LDFlute_stac_A4_v3_rr1.wav", 81, -31.2, 0.029, 0.26)]
# French horn without the clipped F4 file (D2 .. C3 files = D3 .. C4).
HORN = [("Brass/MOHorn_stac_D2_v3_rr1.wav", 50, -26.4, 0.016, 0.33),
        ("Brass/MOHorn_stac_F2_v3_rr1.wav", 53, -19.2, 0.007, 0.33),
        ("Brass/MOHorn_stac_A2_v3_rr1.wav", 57, -17.3, 0.010, 0.32),
        ("Brass/MOHorn_stac_C3_v3_rr1.wav", 60, -14.0, 0.010, 0.34)]
TROMBONE = [("Brass/tenortbn_stac_F1_v4_rr1.wav", 41, -34.3, 0.006, 0.32),
            ("Brass/tenortbn_stac_A#1_v4_rr1.wav", 46, -25.4, 0.033, 0.27),
            ("Brass/tenortbn_stac_F2_v4_rr1.wav", 53, -28.0, 0.009, 0.27),
            ("Brass/tenortbn_stac_A#2_v4_rr1.wav", 58, -22.1, 0.012, 0.28),
            ("Brass/tenortbn_stac_D3_v4_rr1.wav", 62, -22.9, 0.019, 0.26),
            ("Brass/tenortbn_stac_F3_v4_rr1.wav", 65, -23.4, 0.032, 0.25)]
FM_PIANO = [("FMKeys/FMPiano_C3_vl3.wav", 48, -23.4, 0.001, 6.24),
            ("FMKeys/FMPiano_C4_vl3.wav", 60, -23.8, 0.000, 4.50),
            ("FMKeys/FMPiano_C5_vl3.wav", 72, -24.2, 0.000, 3.20)]
TINE_PIANO = [("Synth/ATFS1_TinePiano_C3_v110.wav", 48, -9.0, 0.000, 1.24),
              ("Synth/ATFS1_TinePiano_E3_v110.wav", 52, -7.9, 0.000, 1.37),
              ("Synth/ATFS1_TinePiano_G3_v110.wav", 55, -11.4, 0.000, 1.85),
              ("Synth/ATFS1_TinePiano_C4_v110.wav", 60, -8.7, 0.000, 1.02)]
# Mbira tines without the most out-of-tune ones (F#4 +44 c, A4 -40 c).
# The B4 tine rings 70-110 cents off its neighbours in renders, so it is left out too.
MBIRA = [("Mallets/Mbira6_Normal_MainSpirit_C#4_k2_vl3_rr2.wav", 73, -26.2, 0.002, 0.54),
         ("Mallets/Mbira6_Normal_MainSpirit_D#4_k13_vl3_rr2.wav", 75, -28.7, 0.002, 0.60)]
LALA = [("Synth/ATFS1_LaLaLead_A3_v100.wav", 57, -11.1, 0.007, 2.31),
        ("Synth/ATFS1_LaLaLead_E4_v100.wav", 64, -10.7, 0.001, 2.35)]
# Chiptune voices: synthesized by Tools/gen_chiptune.py (the project's own material).
CHIP_PLUCK = [("Chiptune/Chip_Pulse25_Pluck_C3.wav", 48, -7.6, 0.000, 0.45),
              ("Chiptune/Chip_Pulse25_Pluck_C4.wav", 60, -7.6, 0.000, 0.45),
              ("Chiptune/Chip_Pulse25_Pluck_C5.wav", 72, -7.6, 0.000, 0.45)]
CHIP_LEAD = [("Chiptune/Chip_Pulse50_Lead_C4.wav", 60, -5.7, 0.000, 0.85)]
CHIP_BASS = [("Chiptune/Chip_TriBass_C2.wav", 36, -7.3, 0.000, 0.35),
             ("Chiptune/Chip_TriBass_G2.wav", 43, -7.3, 0.000, 0.35),
             ("Chiptune/Chip_TriBass_C3.wav", 48, -7.4, 0.000, 0.35)]
ACID_LINE = [("SynthBass/AT20V_AcidBass_C2_v100.wav", 24, -20.1, 0.001, 0.73),
             ("SynthBass/AT20V_AcidBass_E2_v100.wav", 28, -18.1, 0.001, 0.73),
             ("SynthBass/AT20V_AcidBass_A2_v100.wav", 33, -16.9, 0.000, 0.80)]
TWANG = [("Guitar/Thrum_TwangNote_E3_v100.wav", 52, -18.3, 0.001, 0.91),
         ("Guitar/Thrum_TwangNote_B3_v100.wav", 59, -16.3, 0.002, 0.83)]


def pick(table, midi, max_pitch=15):
    """(sample entry, pitch in semitones) for a note. A list table picks the nearest root; a dict table maps each note
    number to its (entry, pitch) directly (pattern_fever.py: snare hits pitched by fractions of a semitone)."""
    if isinstance(table, dict):
        s, pitch = table[midi]
        assert -max_pitch <= pitch <= max_pitch, (s[0], midi, pitch)
        return s, pitch
    s = min(table, key=lambda x: (abs(midi - x[1]), -x[1]))
    pitch = midi - s[1]
    assert -max_pitch <= pitch <= max_pitch, (s[0], midi, pitch)
    return s, pitch


# --- wave 1 loops (2026-11-29): more unused candidates, measured the same way ---
FAT_SAW = [("Synth/AT700_FatSawLead_A3_v100.wav", 57, -12.9, 0.001, 1.58),
           ("Synth/AT700_FatSawLead_E4_v100.wav", 64, -12.8, 0.001, 1.58),
           ("Synth/AT700_FatSawLead_A4_v100.wav", 69, -11.7, 0.001, 1.60)]
SYNTH_FLUTE = [("Synth/AT700_Flute_D4_v96.wav", 62, -8.4, 0.007, 1.58),
               ("Synth/AT700_Flute_A4_v96.wav", 69, -8.9, 0.005, 1.56)]
BREATH_FLUTE = [("Synth/ATFS1_BreathFlute_D4_v96.wav", 62, -10.3, 0.001, 1.81),
                ("Synth/ATFS1_BreathFlute_A4_v96.wav", 69, -10.2, 0.001, 2.00)]
HIGH_CHOIR = [("Synth/ATFS1_HighChoir_E4_v90.wav", 64, -11.3, 0.073, 4.14),
              ("Synth/ATFS1_HighChoir_B4_v90.wav", 71, -10.5, 0.070, 4.09)]
RESO_PLUCK = [("Synth/AT20V_ResoPluck_A3_v100.wav", 57, -11.7, 0.001, 0.26),
              ("Synth/AT20V_ResoPluck_C4_v100.wav", 60, -11.7, 0.000, 0.23),
              ("Synth/AT20V_ResoPluck_E4_v100.wav", 64, -11.7, 0.000, 0.20),
              ("Synth/AT20V_ResoPluck_A4_v100.wav", 69, -11.8, 0.000, 0.16)]
DI_GUITAR = [("Guitar/Thrum_DINote_E3_v100.wav", 52, -14.1, 0.001, 1.02),
             ("Guitar/Thrum_DINote_A3_v100.wav", 57, -14.5, 0.002, 1.02),
             ("Guitar/Thrum_DINote_E4_v100.wav", 64, -15.9, 0.003, 1.01)]

# --- wave 1b / 2 / 3 (2026-11-29): measured like the tables above (FLAC drum kits decoded and MD5-checked) ---
VIBE_MALLET = [("Synth/DeviceNTI_VibeMallet_C4_v100.wav", 60, -11.0, 0.001, 0.63),
               ("Synth/DeviceNTI_VibeMallet_Eb4_v100.wav", 63, -13.1, 0.001, 0.88),
               ("Synth/DeviceNTI_VibeMallet_G4_v100.wav", 67, -10.4, 0.000, 1.15)]
# Tuned "cow" synth: the files sound an octave above their names and stop without a fade (play them short).
COW_SYNTH = [("Synth/Cowsynth_tuned_g3.wav", 67, -10.5, 0.000, 4.18),
             ("Synth/Cowsynth_tuned_a3.wav", 69, -9.4, 0.000, 13.18),
             ("Synth/Cowsynth_tuned_c4.wav", 72, -11.4, 0.000, 6.52),
             ("Synth/Cowsynth_tuned_d4.wav", 74, -9.2, 0.000, 7.18),
             ("Synth/Cowsynth_tuned_e4.wav", 76, -9.6, 0.000, 7.51)]
# Fuzz power chord A5: the A1 fundamental is 30 dB down, so it is heard as A2-E3-A3 (root 45).
FUZZ_POWER = [("Guitar/Thrum_FuzzPowerA5_A1E2A2_v100.wav", 45, -13.3, 0.025, 2.32)]
HARMONIC_BELL = [("Guitar/Thrum_HarmonicBell_E4_v100.wav", 64, -20.2, 0.001, 2.01),
                 ("Guitar/Thrum_HarmonicBell_B4_v100.wav", 71, -16.3, 0.002, 1.72)]
# Drum kits (General MIDI numbers, every sound at pitch 0): jazz = Virtuosity (mid mics), rock = BigRusty.
JAZZ_KIT = [("AcousticDrums/JazzKit/Virtuosity_mid_kick_snoff_vl4_rr1.flac", 36, -21.3, 0.010, 0.40),
            ("AcousticDrums/JazzKit/Virtuosity_mid_snare_crossstick_vl16.flac", 37, -31.6, 0.010, 0.23),
            ("AcousticDrums/JazzKit/Virtuosity_mid_snare_center_vl36.flac", 38, -15.8, 0.011, 0.23),
            ("AcousticDrums/JazzKit/Virtuosity_mid_snare_rimshot_vl12.flac", 40, -18.5, 0.010, 0.27),
            ("AcousticDrums/JazzKit/Virtuosity_mid_ltom_center_vl16.flac", 43, -15.4, 0.009, 1.02),
            ("AcousticDrums/JazzKit/Virtuosity_mid_hh_closed_vl4_rr1.flac", 42, -34.2, 0.008, 0.27),
            ("AcousticDrums/JazzKit/Virtuosity_mid_hh_pedal_vl3_rr1.flac", 44, -36.0, 0.057, 0.22),
            ("AcousticDrums/JazzKit/Virtuosity_mid_hh_open_vl4_rr1.flac", 46, -25.5, 0.008, 1.96),
            ("AcousticDrums/JazzKit/Virtuosity_mid_htom_center_vl16.flac", 48, -17.5, 0.009, 0.39),
            ("AcousticDrums/JazzKit/Virtuosity_mid_crash_crash_vl3_rr1.flac", 49, -26.0, 0.008, 3.08),
            ("AcousticDrums/JazzKit/Virtuosity_mid_ride_ride_vl3_rr1.flac", 51, -41.9, 0.007, 5.11),
            ("AcousticDrums/JazzKit/Virtuosity_mid_ride_bell_vl3_rr1.flac", 53, -34.7, 0.007, 2.59),
            ("AcousticDrums/JazzKit/Virtuosity_mid_snare_roll_vl5.wav", 100, -18.0, 0.011, 9.92)]
# Lo-fi kit (style 5, 2026-11-29): the Virtuosity kit's lo-fi mic for kick / snare / hat, the mid mics for the rest.
LOFI_KIT = [("AcousticDrums/JazzKit/Virtuosity_lofi_kick_snoff_vl4_rr1.flac", 36, -30.6, 0.009, 0.52),
            ("AcousticDrums/JazzKit/Virtuosity_mid_snare_crossstick_vl16.flac", 37, -31.6, 0.010, 0.23),
            ("AcousticDrums/JazzKit/Virtuosity_lofi_snare_center_vl36.flac", 38, -19.1, 0.010, 0.28),
            ("AcousticDrums/JazzKit/Virtuosity_lofi_hh_closed_vl4_rr1.flac", 42, -28.0, 0.008, 0.26),
            ("AcousticDrums/JazzKit/Virtuosity_mid_hh_open_vl4_rr1.flac", 46, -25.5, 0.008, 1.96)]
ROCK_KIT = [("AcousticDrums/RockKit/BigRusty_kick_k_vl14_rr1.flac", 36, -14.1, 0.001, 0.09),
            ("AcousticDrums/RockKit/BigRusty_oh_sn_ss_vl4_rr1.flac", 37, -31.3, 0.003, 0.33),
            ("AcousticDrums/RockKit/BigRusty_oh_sn_center_vl10_rr1.flac", 38, -24.1, 0.003, 0.33),
            ("AcousticDrums/RockKit/BigRusty_oh_sn_rims_vl6_rr1.flac", 40, -23.2, 0.003, 0.29),
            ("AcousticDrums/RockKit/BigRusty_cl_t22_vl7_rr1.flac", 41, -15.8, 0.000, 1.08),
            ("AcousticDrums/RockKit/BigRusty_oh_ht_cl_vl6_rr1.flac", 42, -29.6, 0.002, 0.32),
            ("AcousticDrums/RockKit/BigRusty_cl_t18_vl8_rr1.flac", 43, -13.9, 0.000, 0.31),
            ("AcousticDrums/RockKit/BigRusty_oh_ht_open_vl6_rr1.flac", 46, -27.2, 0.002, 3.01),
            ("AcousticDrums/RockKit/BigRusty_cl_t14_vl6_rr1.flac", 47, -18.0, 0.000, 0.59),
            ("AcousticDrums/RockKit/BigRusty_oh_cr_vl5_rr1.flac", 49, -30.6, 0.001, 4.48),
            ("AcousticDrums/RockKit/BigRusty_oh_rd_vl10_rr1.flac", 51, -30.7, 0.002, 2.97),
            ("AcousticDrums/RockKit/BigRusty_oh_cn_vl5_rr1.flac", 52, -28.0, 0.002, 2.21),
            ("AcousticDrums/RockKit/BigRusty_oh_rd_bl_vl4_rr1.flac", 53, -33.7, 0.002, 1.05)]
# Chord samples (wave 2): one table per chord quality; a note's MIDI is the chord root it plays.
CHIP_ARP_MAJOR = [("Chiptune/Chip_Arp_F.wav", 53, -6.4, 0.000, 0.45), ("Chiptune/Chip_Arp_G.wav", 55, -6.4, 0.000, 0.45),
                  ("Chiptune/Chip_Arp_C.wav", 60, -6.4, 0.000, 0.45)]
CHIP_ARP_MINOR = [("Chiptune/Chip_Arp_Am.wav", 57, -6.4, 0.000, 0.45)]
ORGAN_POWER = [("Synth/DeviceNTI_SundayOrgan_F2C3F3_v100.wav", 41, -12.2, 0.000, 1.01),
               ("Synth/DeviceNTI_SundayOrgan_C3G3C4_v100.wav", 48, -12.8, 0.001, 0.96)]
HAMMER_MINOR = [("Synth/DeviceNTI_HammerStab_C3Eb3G3_v100.wav", 48, -13.5, 0.000, 0.58),
                ("Synth/DeviceNTI_HammerStab_F3Ab3C4_v100.wav", 53, -13.1, 0.000, 0.62)]
HORN_MINOR = [("Synth/DeviceNTI_HornSection_G3Bb3D4_v100.wav", 55, -12.3, 0.000, 1.05)]
FUNK_TINE_MINOR7 = [("Synth/DeviceNTI_FunkTine_C3Eb3G3Bb3_v110.wav", 48, -13.2, 0.000, 1.09)]
EM_STRUM = [("Guitar/Thrum_CleanChordEm_E2B2E3G3B3E4_v100.wav", 40, -20.6, 0.001, 1.59)]
# Bass voices (wave 3, pattern_bed.BASS_VOICES): basses whose range covers the bed's F1..D3.
FORMANT_BASS = [("SynthBass/ATFS1_FormantBass_E1_v100.wav", 28, -11.8, 0.001, 0.90),
                ("SynthBass/ATFS1_FormantBass_A1_v100.wav", 33, -11.7, 0.000, 0.81),
                ("SynthBass/ATFS1_FormantBass_E2_v100.wav", 40, -11.5, 0.000, 0.80)]
DEEP_ROOT_BASS = [("SynthBass/AT303_DeepRoot_F1_v100.wav", 29, -25.3, 0.002, 0.30),
                  ("SynthBass/AT303_DeepRoot_C2_v100.wav", 36, -12.2, 0.001, 0.69)]
HOTBOX_BASS = [("SynthBass/AT303_HotBox_D2_v100.wav", 38, -14.7, 0.001, 0.36),
               ("SynthBass/AT303_HotBox_A2_v100.wav", 45, -9.6, 0.001, 0.58)]
SCREAMER_BASS = [("SynthBass/AT303_Screamer_A2_v127.wav", 45, -13.7, 0.001, 0.49),
                 ("SynthBass/AT303_Screamer_E3_v127.wav", 52, -13.6, 0.001, 0.49)]
# Transition effects (wave 3): a thunder roll, and a gong for fever's impact (it sounds C). (A rising sync sweep was
# dropped on 2026-11-29: its "boing" at phrase ends came too often.)
THUNDER = [("Synth/AT700_Thunder_C2_v100.wav", 36, -12.3, 0.009, 5.34)]
GONG = [("Synth/DeviceNTI_HollowGong_C2_v100.wav", 24, -9.1, 0.064, 1.59)]


# Fine tuning (cents the sample is measured sharp; negative = flat): instruments.py plays it that much lower, so these
# guest-loop samples sit in tune with the bed. Measured with YIN (sample tables above) and checked by rendering every
# note from the built bank (2026-11-27).
TUNE_CENTS = {
    "Synth/ATFS1_LaLaLead_A3_v100.wav": 23, "Synth/ATFS1_LaLaLead_E4_v100.wav": 28,
    "Mallets/Mbira6_Normal_MainSpirit_C#4_k2_vl3_rr2.wav": 16,
    "Mallets/Mbira6_Normal_MainSpirit_D#4_k13_vl3_rr2.wav": 28,
    "Woodwinds/DCClar_stac_D3_v3_rr1_sum.wav": -30, "Woodwinds/DCClar_stac_F3_v3_rr1_sum.wav": -37,
    "Woodwinds/DCClar_stac_A#3_v3_rr1_sum.wav": -8, "Woodwinds/DCClar_stac_D4_v3_rr1_sum.wav": -15,
    "Woodwinds/DCClar_stac_F4_v3_rr1_sum.wav": -12,
    "Synth/AT20V_ResoPluck_A3_v100.wav": -16, "Synth/AT20V_ResoPluck_C4_v100.wav": -15,
    "Synth/AT20V_ResoPluck_E4_v100.wav": -14,
    "Synth/AT700_FatSawLead_E4_v100.wav": -11,
    "SynthBass/AT303_HotBox_D2_v100.wav": -20, "SynthBass/AT303_HotBox_A2_v100.wav": -11,
    "Guitar/Thrum_BaritoneNote_E2_v100.wav": 14,
}
