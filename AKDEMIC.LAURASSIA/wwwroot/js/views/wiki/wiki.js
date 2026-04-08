function initializeSummerNote(currentCultureName) {

    var lang;

    switch (currentCultureName) {
        case "es":
            lang = "es-ES";
            break;
        case "pt":
            lang = "pt-BR";
            break;
        case "en":
            lang = "en-US";
            break;
        default:
            lang = null;
    }

    $('#summernote').summernote({
        height: 400,
        tabsize: 2,
        lang: lang,
        popover: {
            image: [],
            link: [],
            air: []
        }
    });

    $("#summernote").on('summernote.blur', function () {
        $('#Text').val($('#summernote').summernote('code'));
        $('#Plain_Text').val($('#summernote').summernote('code').replace(/<\/?[^>]+(>|$)/g, ""));
    });
}

