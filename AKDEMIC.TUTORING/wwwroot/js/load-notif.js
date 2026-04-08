$(function () {
    $.ajax({
        url: "/api/notificaciones/ultimas-get".proto().parseURL()
    }).done(function (result) {
        $(".number-notification").html(`${result.length}`);
        result.forEach(function (e, i) {
            let tmp = `<div class="m-list-timeline__item"><span class="m-list-timeline__badge -m-list-timeline__badge--state-success"></span><span class="m-list-timeline__text">${e.notificationMessage}</span><span class="m-list-timeline__time">${e.sendDate}</span></div>`;
            $(".m-list-timeline__items").append(`${tmp}`);
        });
    });
});