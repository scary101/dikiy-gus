window.downloadFile = function (filename, bytes, contentType) {
    const uint8Array = new Uint8Array(bytes);
    const blob = new Blob([uint8Array], { type: contentType });
    const url = window.URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = filename;
    document.body.appendChild(anchor);
    anchor.click();
    document.body.removeChild(anchor);
    window.URL.revokeObjectURL(url);
};
