// Bridge between Unity (C#) and the web page: writes game messages into a hidden
// ARIA live region so that screen readers (NVDA, JAWS, VoiceOver) read them aloud.
mergeInto(LibraryManager.library, {
  AnnounceToScreenReader: function (messagePointer) {
    var message = UTF8ToString(messagePointer);

    // Create the live region the first time it is needed.
    var region = document.getElementById("sr-live");
    if (!region) {
      region = document.createElement("div");
      region.id = "sr-live";
      region.setAttribute("role", "log");
      region.setAttribute("aria-live", "polite");
      region.setAttribute("aria-relevant", "additions");
      // Visually hidden but still available to assistive technology.
      region.style.cssText =
        "position:absolute;width:1px;height:1px;overflow:hidden;clip:rect(0 0 0 0);white-space:nowrap;";
      document.body.appendChild(region);
    }

    // Each message is a new paragraph, so repeated messages are read again.
    var item = document.createElement("p");
    item.textContent = message;
    region.appendChild(item);

    // Keep only the last few messages.
    while (region.childNodes.length > 5) {
      region.removeChild(region.firstChild);
    }
  }
});
