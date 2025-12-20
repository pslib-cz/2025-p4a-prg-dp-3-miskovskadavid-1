## Architektura a návrhové vzory

### Použitý návrhový vzor: Abstract Factory

V projektu je implementován návrhový vzor **Abstract Factory** (reprezentovaný rozhraním `IWordFactory`). Tento vzor byl zvolen pro zapouzdření tvorby rodin souvisejících objektů – v našem případě herních lokací a nepřátel.

### Proč byl zvolen tento přístup?

1.  **Garantovaná konzistence světa**:
    *   Hlavním cílem je zajistit, aby se konkrétní nepřítel vždy generoval pouze ve vhodném prostředí.
    *   Díky továrnám (např. `LakeFactory`) je zaručeno, že s lokací `Lake` (jezero) bude vždy vytvořen odpovídající nepřítel `Shark` (žralok). Tím se eliminuje riziko logických chyb (např. žralok v lese).

2.  **Rozšiřitelnost (Open/Closed Principle)**:
    *   Přidání nového biomu je snadné. Stačí implementovat novou továrnu a příslušné třídy pro lokaci a nepřítele bez nutnosti úpravy existujícího kódu.

3.  **Oddělení odpovědnosti**:
    *   Klientský kód pracuje pouze s rozhraními (`IWordFactory`, `IEnemy`, `ILocation`) a není závislý na konkrétních implementacích.
