# Unity Learning Tutor Metrics Report

## Session Overview
- **Start Time**: 2025-05-14T13:20:44.888885
- **End Time**: None
- **GDD Refinements**: 0
- **Script Purchases**: 0
- **Scene Analyses**: 0
- **Menu Accesses**: 0
- **Current Coin Balance**: 0

## Coin Transactions
| Timestamp | Amount | Reason | Balance |
|-----------|--------|--------|---------|

## Chapter Progress
## Task Details
### Chapter 3 Task 3: Implement Blend Revealer [Expected time to finish it: 60 minutes]
- Started: 2025-05-14T13:20:52.432353
- Completed: None
- Success: False
- Validation Attempts: 1

## Errors
No errors recorded.

## Learning Path
```json
{
  "chapters": [
    {
      "number": 1,
      "title": "Vowel Island: Foundations",
      "tasks": [
        {
          "number": 1,
          "description": "Create Vowel Island Environment [Expected time to finish it: 60 minutes]",
          "explanation": "Set up the background and basic terrain for Vowel Island.",
          "recommended_sprites": [
            "terrain_base_sprite.png",
            "water_sprite.png",
            "sky_background_sprite.png",
            "vowel_cloud_a.png (A-shaped cloud)",
            "vowel_cloud_e.png (E-shaped cloud)",
            "vowel_cloud_i.png (I-shaped cloud)",
            "vowel_cloud_o.png (O-shaped cloud)",
            "vowel_cloud_u.png (U-shaped cloud)"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "VowelIslandEnvironment",
            "children": [
              {
                "name": "Terrain",
                "type": "SpriteRenderer"
              },
              {
                "name": "Water",
                "type": "SpriteRenderer"
              },
              {
                "name": "Sky",
                "type": "SpriteRenderer"
              },
              {
                "name": "CloudA",
                "type": "SpriteRenderer"
              },
              {
                "name": "CloudE",
                "type": "SpriteRenderer"
              },
              {
                "name": "CloudI",
                "type": "SpriteRenderer"
              },
              {
                "name": "CloudO",
                "type": "SpriteRenderer"
              },
              {
                "name": "CloudU",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'VowelIslandEnvironment'.",
            "Add a SpriteRenderer to each child (Terrain, Water, Sky, CloudA, CloudE, CloudI, CloudO, CloudU).",
            "Assign the appropriate sprites to each SpriteRenderer.",
            "Adjust Z-axis to properly layer the sprites (Sky furthest back, Water in front of Terrain).",
            "Scale and position the sprites to create a tropical island environment."
          ]
        },
        {
          "number": 2,
          "description": "Implement Vowel Sound Trigger [Expected time to finish it: 45 minutes]",
          "explanation": "Create interactive zones that play vowel sounds when the player enters them.",
          "recommended_sprites": [
            "vowel_area_a.png",
            "vowel_area_e.png",
            "vowel_area_i.png",
            "vowel_area_o.png",
            "vowel_area_u.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "VowelTrigger_A",
            "components": [
              "BoxCollider2D",
              "AudioSource",
              "VowelTrigger"
            ]
          },
          "steps": [
            "Create a new GameObject for each vowel (VowelTrigger_A, VowelTrigger_E, etc.).",
            "Add a BoxCollider2D component to each trigger and set 'Is Trigger' to true.",
            "Add an AudioSource component to each trigger.",
            "Add a new C# script named 'VowelTrigger' to each trigger. This script will handle playing the sound when the player enters the trigger.",
            "Place the triggers strategically around Vowel Island.",
            "Assign the corresponding vowel sound to the AudioSource component for each trigger.",
            "Add this part of the code in VowelTrigger.cs:",
            "```csharp",
            "public AudioClip vowelSound;",
            "private AudioSource audioSource;",
            "void Start() {",
            "   audioSource = GetComponent<AudioSource>();",
            "   audioSource.clip = vowelSound;",
            "}",
            "void OnTriggerEnter2D(Collider2D other) {",
            "   if (other.CompareTag(\"Player\")) {",
            "       audioSource.Play();",
            "   }",
            "}",
            "```"
          ]
        },
        {
          "number": 3,
          "description": "Create Vowel Island Player [Expected time to finish it: 60 minutes]",
          "explanation": "Implement player character, including movement and animations.",
          "recommended_sprites": [
            "player_idle_1.png",
            "player_idle_2.png",
            "player_walk_1.png",
            "player_walk_2.png",
            "player_jump.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "Player",
            "components": [
              "SpriteRenderer",
              "Animator",
              "Rigidbody2D",
              "BoxCollider2D",
              "PlayerController"
            ]
          },
          "steps": [
            "Create a new GameObject called 'Player'.",
            "Add a SpriteRenderer component to display the player sprite.",
            "Add an Animator component to manage animations.",
            "Add a Rigidbody2D component for physics-based movement.",
            "Add a BoxCollider2D component for collision detection.",
            "Create an Animator Controller asset for the player animations.",
            "Define animations for idle, walking, and jumping states.",
            "Add a new C# script named 'PlayerController' to handle player input and movement.",
            "Attach the PlayerController script to the Player GameObject.",
            "Add this part of the code in PlayerController.cs:",
            "```csharp",
            "public float moveSpeed = 5f;",
            "private Rigidbody2D rb;",
            "void Start() {",
            "   rb = GetComponent<Rigidbody2D>();",
            "}",
            "void Update() {",
            "   float moveX = Input.GetAxis(\"Horizontal\");",
            "   rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);",
            "}",
            "```",
            "Configure player movement speed and jump force in the Inspector."
          ]
        },
        {
          "number": 4,
          "description": "Add Main Camera Follow Player [Expected time to finish it: 30 minutes]",
          "explanation": "Make main camera follow Player when moving around the island",
          "recommended_sprites": [],
          "expected_object": {
            "type": "Camera",
            "name": "MainCamera",
            "components": [
              "CameraFollow"
            ]
          },
          "steps": [
            "Add a new C# script named 'CameraFollow' to camera to follow the Player.",
            "Attach the CameraFollow script to the MainCamera GameObject.",
            "Add this part of the code in CameraFollow.cs:",
            "```csharp",
            "public Transform target;",
            "public float smoothSpeed = 0.125f;",
            "public Vector3 offset;",
            "void FixedUpdate() {",
            "   Vector3 desiredPosition = target.position + offset;",
            "   Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);",
            "   transform.position = smoothedPosition;",
            "}",
            "```",
            "Drag the player in the target field of Camera",
            "Configure Camera offset to position of Player"
          ]
        },
        {
          "number": 5,
          "description": "Vowel Island Gameplay Test [Expected time to finish it: 30 minutes]",
          "explanation": "Ensure the created island can be played",
          "recommended_sprites": [],
          "expected_object": {},
          "steps": [
            "Open Vowel Island Scene",
            "Click the Play button",
            "Ensure movement and the vowel sounds work as intended"
          ]
        }
      ]
    },
    {
      "number": 2,
      "title": "Consonant Castle: Structure",
      "tasks": [
        {
          "number": 1,
          "description": "Build Consonant Castle Environment [Expected time to finish it: 75 minutes]",
          "explanation": "Create a medieval castle environment with consonant-themed architectural elements.",
          "recommended_sprites": [
            "castle_wall_sprite.png (For building walls)",
            "castle_tower_sprite.png (For tower creation)",
            "consonant_block_b.png (B-shaped block)",
            "consonant_block_c.png (C-shaped block)",
            "consonant_block_d.png (D-shaped block)",
            "consonant_block_f.png (F-shaped block)",
            "consonant_gate.png (Main entrance to the castle)"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "ConsonantCastleEnvironment",
            "children": [
              {
                "name": "CastleWalls",
                "type": "SpriteRenderer"
              },
              {
                "name": "CastleTowers",
                "type": "SpriteRenderer"
              },
              {
                "name": "ConsonantB",
                "type": "SpriteRenderer"
              },
              {
                "name": "ConsonantC",
                "type": "SpriteRenderer"
              },
              {
                "name": "ConsonantD",
                "type": "SpriteRenderer"
              },
              {
                "name": "ConsonantF",
                "type": "SpriteRenderer"
              },
              {
                "name": "CastleGate",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'ConsonantCastleEnvironment'.",
            "Add SpriteRenderer components to each child object (CastleWalls, CastleTowers, ConsonantB, etc.).",
            "Assign the appropriate sprites to each SpriteRenderer.",
            "Scale and position the sprites to create a castle environment.",
            "Add colliders to environment to make sure that the Player cannot pass by",
            "Consider adding animations to the consonants."
          ]
        },
        {
          "number": 2,
          "description": "Implement Consonant Block Interaction [Expected time to finish it: 60 minutes]",
          "explanation": "Create interactive consonant blocks that trigger sounds and animations when touched.",
          "recommended_sprites": [
            "consonant_block_b_interactive.png",
            "consonant_block_c_interactive.png",
            "consonant_block_d_interactive.png",
            "consonant_block_f_interactive.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "ConsonantBlock_B",
            "components": [
              "BoxCollider2D",
              "AudioSource",
              "ConsonantBlock"
            ]
          },
          "steps": [
            "Create a new GameObject for each consonant block (ConsonantBlock_B, ConsonantBlock_C, etc.).",
            "Add a BoxCollider2D component to each block and set 'Is Trigger' to true.",
            "Add an AudioSource component to each block.",
            "Create a new C# script named 'ConsonantBlock' to handle the sound and animation when the player interacts with the block.",
            "Attach the ConsonantBlock script to each block.",
            "Assign the appropriate consonant sound to the AudioSource component for each block.",
            "Add the following code in ConsonantBlock.cs:",
            "```csharp",
            "public AudioClip consonantSound;",
            "private AudioSource audioSource;",
            "void Start() {",
            "   audioSource = GetComponent<AudioSource>();",
            "   audioSource.clip = consonantSound;",
            "}",
            "void OnTriggerEnter2D(Collider2D other) {",
            "   if (other.CompareTag(\"Player\")) {",
            "       audioSource.Play();",
            "   }",
            "}",
            "```"
          ]
        },
        {
          "number": 3,
          "description": "Create Word Formation Puzzle [Expected time to finish it: 90 minutes]",
          "explanation": "Develop a puzzle where players form simple words by arranging consonant blocks.",
          "recommended_sprites": [
            "puzzle_slot.png",
            "correct_marker.png",
            "incorrect_marker.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "WordPuzzle",
            "children": [
              {
                "name": "Slot1",
                "type": "SpriteRenderer"
              },
              {
                "name": "Slot2",
                "type": "SpriteRenderer"
              },
              {
                "name": "CheckButton",
                "type": "Button"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'WordPuzzle'.",
            "Design the puzzle layout using the provided sprites (puzzle slots, check button).",
            "Implement a C# script to handle the puzzle logic. This script should:",
            "a. Allow the player to drag and drop consonant blocks into the puzzle slots.",
            "b. Check if the arrangement forms a valid word when the 'Check' button is pressed.",
            "c. Provide visual feedback (correct/incorrect markers) based on the answer.",
            "d. Reward player for solving correct word",
            "Add this part of the code to script:",
            "```csharp",
            "public class WordPuzzle : MonoBehaviour",
            "{",
            "   public string correctWord = \"bat\";",
            "   public string playerWord;",
            "   public GameObject correctMarker;",
            "   public void CheckWord()",
            "   {",
            "       if (playerWord == correctWord)",
            "       {",
            "           correctMarker.SetActive(true);",
            "           // Reward player",
            "       }",
            "       else",
            "       {",
            "           correctMarker.SetActive(false);",
            "       }",
            "   }",
            "}"
          ]
        },
        {
          "number": 4,
          "description": "Add Consonant Castle Camera [Expected time to finish it: 30 minutes]",
          "explanation": "Set the camera to follow the character across the level",
          "recommended_sprites": [],
          "expected_object": {
            "type": "Camera",
            "name": "MainCamera",
            "components": [
              "CameraFollow"
            ]
          },
          "steps": [
            "Add a new C# script named 'CameraFollow' to camera to follow the Player.",
            "Attach the CameraFollow script to the MainCamera GameObject.",
            "Add this part of the code in CameraFollow.cs:",
            "```csharp",
            "public Transform target;",
            "public float smoothSpeed = 0.125f;",
            "public Vector3 offset;",
            "void FixedUpdate() {",
            "   Vector3 desiredPosition = target.position + offset;",
            "   Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);",
            "   transform.position = smoothedPosition;",
            "}",
            "```",
            "Drag the player in the target field of Camera",
            "Configure Camera offset to position of Player"
          ]
        },
        {
          "number": 5,
          "description": "Consonant Castle Gameplay Test [Expected time to finish it: 30 minutes]",
          "explanation": "Ensure the created level can be played",
          "recommended_sprites": [],
          "expected_object": {},
          "steps": [
            "Open Consonant Castle Scene",
            "Click the Play button",
            "Ensure movement and the puzzle works as intended"
          ]
        }
      ]
    },
    {
      "number": 3,
      "title": "Blend Bayou: Patterns",
      "tasks": [
        {
          "number": 1,
          "description": "Create Blend Bayou Swamp Environment [Expected time to finish it: 75 minutes]",
          "explanation": "Set up a swamp environment with blend-themed flora and fauna.",
          "recommended_sprites": [
            "swamp_terrain_sprite.png",
            "swamp_tree_sprite.png (e.g., 'str' - string)",
            "swamp_plant_sprite.png (e.g., 'spl' - splash)",
            "lilypad_sprite.png",
            "fog_effect_sprite.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "BlendBayouEnvironment",
            "children": [
              {
                "name": "SwampTerrain",
                "type": "SpriteRenderer"
              },
              {
                "name": "SwampTree",
                "type": "SpriteRenderer"
              },
              {
                "name": "SwampPlant",
                "type": "SpriteRenderer"
              },
              {
                "name": "LilyPads",
                "type": "SpriteRenderer"
              },
              {
                "name": "Fog",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'BlendBayouEnvironment'.",
            "Add SpriteRenderer components to each child object.",
            "Assign the appropriate sprites, ensuring the swamp is filled with visual representation of blends.",
            "Scale and position the sprites to create a swamp environment.",
            "Consider using a particle system for fog effects to create swamp vibe."
          ]
        },
        {
          "number": 2,
          "description": "Implement Blend Sound Mixing Station [Expected time to finish it: 90 minutes]",
          "explanation": "Create an interactive station where players blend sounds to form words. Drag sound fragments to form words",
          "recommended_sprites": [
            "sound_fragment_sprite_st.png",
            "sound_fragment_sprite_pl.png",
            "sound_fragment_sprite_sh.png",
            "sound_fragment_sprite_ee.png",
            "sound_fragment_sprite_ip.png",
            "mix_button.png",
            "speaker_sprite.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "SoundMixingStation",
            "children": [
              {
                "name": "FragmentST",
                "type": "SpriteRenderer"
              },
              {
                "name": "FragmentPL",
                "type": "SpriteRenderer"
              },
              {
                "name": "MixButton",
                "type": "Button"
              },
              {
                "name": "Speaker",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'SoundMixingStation'.",
            "Add interactive components to the sound fragments and mixing station.",
            "Implement a C# script that:",
            "a. Allows players to drag and drop sound fragments onto the mixing station.",
            "b. Combines the sounds when the 'Mix' button is pressed.",
            "c. Plays the blended sound through the speaker.",
            "d. Checks if the blended sound forms a correct word.",
            "e. Provides visual feedback based on the accuracy of the word.",
            "Add this to the script",
            "```csharp",
            "public class SoundMixingStation : MonoBehaviour",
            "{",
            "   public AudioClip st_sound;",
            "   public AudioClip ee_sound;",
            "   private AudioSource audioSource;",
            "   void Start()",
            "   {",
            "       audioSource = GetComponent<AudioSource>();",
            "   }",
            "   public void PlaySound()",
            "   {",
            "       audioSource.PlayOneShot(st_sound);",
            "       audioSource.PlayOneShot(ee_sound);",
            "   }",
            "}",
            "```",
            "Configure a blending mechanism to make it work"
          ]
        },
        {
          "number": 3,
          "description": "Implement Blend Revealer [Expected time to finish it: 60 minutes]",
          "explanation": "Create a light or vision mechanic that reveals hidden blend patterns in the environment.",
          "recommended_sprites": [
            "lantern_sprite.png",
            "spotlight_effect.png",
            "hidden_blend_st.png",
            "hidden_blend_pl.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "BlendRevealer",
            "components": [
              "SpriteRenderer",
              "BlendRevealerScript"
            ]
          },
          "steps": [
            "Create a GameObject representing the lantern or spotlight.",
            "Add a SpriteRenderer and a light source (e.g., Point Light 2D).",
            "Create the hidden blend pattern sprites (e.g., hidden_blend_st.png).",
            "Create a C# script that:",
            "a. Enables the player to control the lantern or spotlight.",
            "b. Reveals the hidden blend patterns when the light shines on them.",
            "c. Activates the blend sound and visual effects when the blend is revealed.",
            "Add this to the script",
            "```csharp",
            "public class BlendRevealerScript : MonoBehaviour",
            "{",
            "   public float revealDistance = 5f;",
            "   public LayerMask revealableLayer;",
            "   public void RevealBlends()",
            "   {",
            "       Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, revealDistance, revealableLayer);",
            "       foreach (var hitCollider in hitColliders)",
            "       {",
            "           if (hitCollider.GetComponent<Revealable>())",
            "           {",
            "               hitCollider.GetComponent<Revealable>().Reveal();",
            "           }",
            "       }",
            "   }",
            "}",
            "```"
          ]
        },
        {
          "number": 4,
          "description": "Add Blend Bayou Camera [Expected time to finish it: 30 minutes]",
          "explanation": "Set the camera to follow the character across the level",
          "recommended_sprites": [],
          "expected_object": {
            "type": "Camera",
            "name": "MainCamera",
            "components": [
              "CameraFollow"
            ]
          },
          "steps": [
            "Add a new C# script named 'CameraFollow' to camera to follow the Player.",
            "Attach the CameraFollow script to the MainCamera GameObject.",
            "Add this part of the code in CameraFollow.cs:",
            "```csharp",
            "public Transform target;",
            "public float smoothSpeed = 0.125f;",
            "public Vector3 offset;",
            "void FixedUpdate() {",
            "   Vector3 desiredPosition = target.position + offset;",
            "   Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);",
            "   transform.position = smoothedPosition;",
            "}",
            "```",
            "Drag the player in the target field of Camera",
            "Configure Camera offset to position of Player"
          ]
        },
        {
          "number": 5,
          "description": "Blend Bayou Gameplay Test [Expected time to finish it: 30 minutes]",
          "explanation": "Ensure the created level can be played",
          "recommended_sprites": [],
          "expected_object": {},
          "steps": [
            "Open Blend Bayou Scene",
            "Click the Play button",
            "Ensure movement and the mixing station works as intended"
          ]
        }
      ]
    },
    {
      "number": 4,
      "title": "Word Nexus: Mastery",
      "tasks": [
        {
          "number": 1,
          "description": "Design Word Nexus Library Environment [Expected time to finish it: 75 minutes]",
          "explanation": "Create an ancient library and knowledge repository setting.",
          "recommended_sprites": [
            "bookshelf_sprite.png",
            "ancient_scroll_sprite.png",
            "rune_stone_sprite.png",
            "word_portal_sprite.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "WordNexusEnvironment",
            "children": [
              {
                "name": "BookShelves",
                "type": "SpriteRenderer"
              },
              {
                "name": "Scrolls",
                "type": "SpriteRenderer"
              },
              {
                "name": "RuneStones",
                "type": "SpriteRenderer"
              },
              {
                "name": "WordPortal",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'WordNexusEnvironment'.",
            "Add SpriteRenderer components to each child object.",
            "Assign the appropriate sprites to create a library environment.",
            "Scale and position the sprites to create a library environment.",
            "Use runes to add an ancient vibe to the game"
          ]
        },
        {
          "number": 2,
          "description": "Develop Living Library System [Expected time to finish it: 90 minutes]",
          "explanation": "Implement a dynamic system where mastered words create stories and change the environment.",
          "recommended_sprites": [
            "animated_text_effect.png",
            "environment_change_effect.png",
            "story_book_sprite.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "LivingLibrary",
            "children": [
              {
                "name": "AnimatedText",
                "type": "SpriteRenderer"
              },
              {
                "name": "EnvironmentEffect",
                "type": "ParticleSystem"
              },
              {
                "name": "StoryBook",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'LivingLibrary'.",
            "Design sprites for animated text, environmental effects, and story books.",
            "Implement a C# script that:",
            "a. Tracks the mastered words.",
            "b. Generates short stories using the mastered words.",
            "c. Displays the stories using animated text effects.",
            "d. Changes the environment based on the theme or content of the stories.",
            "Add this to the script",
            "```csharp",
            "public class LivingLibrary : MonoBehaviour",
            "{",
            "   public List<string> masteredWords;",
            "   public GameObject animatedTextPrefab;",
            "   public void GenerateStory()",
            "   {",
            "       string story = \"Once upon a time, there was a \" + masteredWords[0] + \".\";",
            "       GameObject animatedText = Instantiate(animatedTextPrefab, transform.position, Quaternion.identity);",
            "       animatedText.GetComponent<TextMesh>().text = story;",
            "   }",
            "}",
            "```"
          ]
        },
        {
          "number": 3,
          "description": "Create Word Family Challenge [Expected time to finish it: 60 minutes]",
          "explanation": "Design challenges that focus on identifying and forming word families.",
          "recommended_sprites": [
            "word_family_tree.png",
            "root_word_sprite.png",
            "suffix_sprite.png",
            "word_card.png"
          ],
          "expected_object": {
            "type": "GameObject",
            "name": "WordFamilyChallenge",
            "children": [
              {
                "name": "FamilyTree",
                "type": "SpriteRenderer"
              },
              {
                "name": "RootWord",
                "type": "SpriteRenderer"
              },
              {
                "name": "Suffix",
                "type": "SpriteRenderer"
              },
              {
                "name": "WordCard",
                "type": "SpriteRenderer"
              }
            ]
          },
          "steps": [
            "Create a new GameObject called 'WordFamilyChallenge'.",
            "Design sprites for word families, root words, suffixes, and word cards.",
            "Implement a C# script that:",
            "a. Presents root words and suffixes.",
            "b. Allows the player to combine them to form word family members.",
            "c. Checks if the formed word is a valid member of the word family.",
            "d. Provides visual feedback based on correctness.",
            "Add this to script",
            "```csharp",
            "public class WordFamilyChallenge : MonoBehaviour",
            "{",
            "   public string rootWord = \"act\";",
            "   public string[] suffixes = {\"ing\", \"ion\"};",
            "   public void CheckWordFamily()",
            "   {",
            "       // Logic to combine root words and suffixes and check if the word is valid",
            "   }",
            "}",
            "```"
          ]
        },
        {
          "number": 4,
          "description": "Add Word Nexus Camera [Expected time to finish it: 30 minutes]",
          "explanation": "Set the camera to follow the character across the level",
          "recommended_sprites": [],
          "expected_object": {
            "type": "Camera",
            "name": "MainCamera",
            "components": [
              "CameraFollow"
            ]
          },
          "steps": [
            "Add a new C# script named 'CameraFollow' to camera to follow the Player.",
            "Attach the CameraFollow script to the MainCamera GameObject.",
            "Add this part of the code in CameraFollow.cs:",
            "```csharp",
            "public Transform target;",
            "public float smoothSpeed = 0.125f;",
            "public Vector3 offset;",
            "void FixedUpdate() {",
            "   Vector3 desiredPosition = target.position + offset;",
            "   Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);",
            "   transform.position = smoothedPosition;",
            "}",
            "```",
            "Drag the player in the target field of Camera",
            "Configure Camera offset to position of Player"
          ]
        },
        {
          "number": 5,
          "description": "Word Nexus Gameplay Test [Expected time to finish it: 30 minutes]",
          "explanation": "Ensure the created level can be played",
          "recommended_sprites": [],
          "expected_object": {},
          "steps": [
            "Open Word Nexus Scene",
            "Click the Play button",
            "Ensure movement and word family challenge works as intended"
          ]
        }
      ]
    }
  ]
}
```
