mergeInto(LibraryManager.library, {
    UpdateGameState: function(statePtr) {
        var state = UTF8ToString(statePtr);
        window.gameState = state;
        console.log('[HexaMerge] Game state changed:', state);
    },

    UpdateScore: function(score) {
        window.currentScore = score;
        console.log('[HexaMerge] Score updated:', score);
    },

    UpdateCombo: function(combo) {
        window.currentCombo = combo;
        console.log('[HexaMerge] Combo updated:', combo);
    },

    OnBlockDropped: function(blockType, x, y) {
        console.log('[HexaMerge] Block dropped:', blockType, 'at', x, y);
        if (window.onBlockDropped) {
            window.onBlockDropped(blockType, x, y);
        }
    },

    OnBlocksMerged: function(count, level) {
        console.log('[HexaMerge] Blocks merged:', count, 'level:', level);
        if (window.onBlocksMerged) {
            window.onBlocksMerged(count, level);
        }
    }
});
