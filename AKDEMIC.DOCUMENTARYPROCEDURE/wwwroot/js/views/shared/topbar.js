var notification = (function () {
	var result = [];
	var pendings = [];

	var loadDependencies = {
		init: function () {
			$.ajax({
				type: "get",
				url: "/get-dependencias"
			})
                .done(function (data) {
                    let newHtml = "";
					if (data.length >= 1) {
						for (let i = 0; i < data.length; i++) {
							newHtml += `<span class="m-dropdown__arrow m-dropdown__arrow--center"></span>`;
							newHtml += `<div class="m-dropdown__inner main_dropdown_groups">`;
							if (data[i].dependencyId !== $(".main_dependencyId").val()) {
								newHtml += ` <div class="m-dropdown__body">
                                        <a class="nav-link m-tabs__link active show dependency-group-list" style="color:black;" data-id=${data[i].dependencyId} href="javascript:;">${data[i].dependencyName}</a>
                                        </div>`;
							}
							newHtml += `</div>`;
						}
					}
                    $(".main_dropdown_groups").html(newHtml);

                    $(".dependency-group-list").click(function () {
                        $('body').addClass('m-page--loading');
                        const id = $(this).data("id");
                        $.ajax({
                            type: "post",
                            url: "/cambiar-dependencia?dependencyId=" + id
                        })
                            .done(function (data) {
                                window.location.reload();
                                //setTimeout(function () {
                                //    $('body').removeClass('m-page--loading');
                                    
                                //},1000);
                            });
                    });
				});
		}
	};

	var events = {
		click: function () {
			$(".sendAlert").on("click", function () {
				var self = $(this);

				self.addLoader();
				$.ajax({
					type: "POST",
					url: ("/alertaInstitucional/enviar").proto().parseURL()
				})
					.done(function (data, textStatus, jqXHR) {
						toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
						self.removeLoader();
					})
					.fail(function (jqXHR, textStatus, errorThrown) {
						toastr.error("Error al enviar la alerta", _app.constants.toastr.title.error);
						self.removeLoader();
					});
			});

			$("#notification #m_topbar_notification_icon").on("click", function () {
				if (pendings.length == 0 && open) {
					setTimeout(function () {
						$("#notification .m-list-timeline__item.new").removeClass("new");
					}, 3e3);
				}
			})
		}
	}

	var init = function () {
		$.ajax({
			type: "GET",
			url: "/notificaciones/get"
		})
			.done(function (data, textStatus, jqXHR) {
				result = data.result;
				var pending = data.pending;
				var title = `${pending} ${pending != 1 ? "Notificación" : "Notificaciones"}`;

				$("#notification .m-dropdown__header-title").text(title);

				if (result.length <= 0) {
					$("#notification .m-list-timeline.m-list-timeline--skin-light").remove();
					$("#notification #topbar_notifications_notifications .m-scrollable #mCSB_1_container").prepend(`
						<div class="m-stack m-stack--ver m-stack--general" style="min-height: 180px;">
							<div class="m-stack__item m-stack__item--center m-stack__item--middle">
								<span class="">¡Listo!<br>Sin notificaciones nuevas.</span>
							</div>
						</div>
					`);
				} else {
					for (var key in result) {
						var value = result[key];

						$("#notification #topbar_notifications_notifications .m-list-timeline__items").append(`
							<div class="m-list-timeline__item${value.read ? " m-list-timeline__item--read" : ""}">
								<span class="m-list-timeline__badge"></span>
								<span class="m-list-timeline__text">
									${value.url != "" ? "<a href=\"/redireccionar/" + value.id + "\" class=\"m-link\">" : ""}${value.text}</a>
									${value.stateText != "" ? " <span class=\"m-badge m-badge--wide " + value.stateColor + "\">" + value.stateText + "</span>" : ""}
								</span>
								<span class="m-list-timeline__time">${value.date}</span>
							</div>
						`);
					}
				}
			})
			.fail(function (jqXHR, textStatus, errorThrown) {
				var responseText = jqXHR.responseText;

				toastr.error(responseText, _app.constants.toastr.title.error);
			});
	}

	var load = {
		recieve: function (notification) {
			pendings.push(notification);
			$("#notification #m_topbar_notification_icon .m-nav__link-icon").addClass("m-animate-shake");
			$("#notification #m_topbar_notification_icon .m-nav__link-badge").addClass("m-badge");

			if (notification.sound) {
				var audio = new Audio('/audio/alarm.mp3');

				audio.play();
			}

			setTimeout(function () {
				$("#notification #m_topbar_notification_icon .m-nav__link-icon").removeClass("m-animate-shake");
				$("#notification #m_topbar_notification_icon .m-nav__link-badge").removeClass("m-badge");
			}, 3e3)
		},
		slopes: function () {
			if (result.length <= 0) {
				$("#notification #topbar_notifications_notifications .m-stack--ver.m-stack--general").remove();
				$("#notification #topbar_notifications_notifications .m-scrollable #mCSB_1_container").prepend(`
					<div class="m-list-timeline m-list-timeline--skin-light">
						<div class="m-list-timeline__items"></div>
					</div>
				`);
			}

			$.ajax({
				type: "GET",
				url: "/notificaciones/noleidos/cantidad/get"
			})
				.done(function (data, textStatus, jqXHR) {
					var title = `${data} ${data != 1 ? "Notificación" : "Notificaciones"}`;

					$("#notification .m-dropdown__header-title").text(title);
				});

			for (var key in result) {
				var value = result[key];

				result.unshift(value);

				$("#notification #topbar_notifications_notifications .m-list-timeline__items").prepend(`
					<div class="m-list-timeline__item${value.read ? " m-list-timeline__item--read" : ""}">
						<span class="m-list-timeline__badge"></span>
						<span class="m-list-timeline__text">
							${value.url != "" ? "<a href=\"/redireccionar/" + value.id + "\" class=\"m-link\">" : ""}${value.text}</a>
							${value.stateText != "" ? " <span class=\"m-badge m-badge--wide " + value.stateColor + "\">" + value.stateText + "</span>" : ""}
						</span>
						<span class="m-list-timeline__time">${value.date}</span>
					</div>
				`);
			}

			pendings = [];

			$(".m-scrollable").animate({
				scrollTop: 0
			}, "slow");

			$("#mCSB_1_container").animate({
				top: 0
			});

			$("#mCSB_1_dragger_vertical").animate({
				top: 0
			});
		}
	}

	var signalR = {
		build: function () {
			var connection = new signalR.HubConnectionBuilder()
				.withUrl(_app.constants.hubs.akdemic.clientProxy.url)
				.build();

			connection.start()
				.then(function () {
					console.log("connected");
				})
				.catch(function (reason) {
					console.error(reason);
				});

			connection.on(_app.constants.hubs.akdemic.clientProxy.methods.notification.recieve, function (user, message) {
				load.recieve(message);
				load.slopes();
			});
		}
	}

	return {
		init: function () {
			//init();
			events.click();
			//signalR.build();
			loadDependencies.init();
		},
		load: {
			recieve: load.recieve,
			slopes: load.slopes
		}
	}
})();

$(function () {
	notification.init();
});