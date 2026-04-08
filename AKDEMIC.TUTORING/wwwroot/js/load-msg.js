$(function () {
    $.ajax({
        url: "/api/mensajes/alumno/get".proto().parseURL()
    }).done(function (result) {
        $(".number-notification").html(`${result.length}`);
        result.forEach(function (e, i) {
            let tmp = `<div class="m-list-timeline__item">`;
            tmp += `         <span class="m-list-timeline__badge -m-list-timeline__badge--state-success"></span>`
            tmp += `         <span class="m-list-timeline__text"><strong>${e.title}</strong><p>${e.text}</p></span>`
            tmp += `         <span class="m-list-timeline__time">${e.time}</span>`
            tmp += `   </div>`;
            $("#topbar_notifications_notifications_1 .m-list-timeline__items").append(`${tmp}`);
            $("#topbar_notifications_notifications_2 .m-list-timeline__items").append(`${tmp}`);
        });
    });
});