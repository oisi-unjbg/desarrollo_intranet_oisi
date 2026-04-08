var announcementHome = (function () {
    var result = {
        viewMore: function () {
            var strViewMore = $(".carousel-item.active input[name='txtAll']")["0"].value;
            $(".carousel-item.active p")["0"].innerHTML = strViewMore;
        }
    }
    return result;
})();