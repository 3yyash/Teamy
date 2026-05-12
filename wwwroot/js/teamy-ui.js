(function () {
  const prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  document.documentElement.classList.add("teamy-js-ready");

  const toast = document.querySelector("[data-teamy-toast]");
  if (toast) {
    requestAnimationFrame(() => toast.classList.add("is-visible"));
    setTimeout(() => toast.classList.remove("is-visible"), 4200);
  }

  const revealCards = document.querySelectorAll(".reveal-card, .teamy-card, .stat-card");
  if ("IntersectionObserver" in window && !prefersReducedMotion) {
    const observer = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("is-revealed");
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12 });

    revealCards.forEach((card) => observer.observe(card));
  } else {
    revealCards.forEach((card) => card.classList.add("is-revealed"));
  }

  document.querySelectorAll(".stat-card strong").forEach((counter) => {
    const target = Number.parseInt(counter.textContent || "0", 10);
    if (!Number.isFinite(target) || prefersReducedMotion) {
      return;
    }

    let current = 0;
    const step = Math.max(1, Math.ceil(target / 30));
    const tick = () => {
      current = Math.min(target, current + step);
      counter.textContent = current.toString();
      if (current < target) {
        requestAnimationFrame(tick);
      }
    };
    counter.textContent = "0";
    requestAnimationFrame(tick);
  });

  function applyFilters(targetSelector) {
    const items = document.querySelectorAll(targetSelector);
    const search = document.querySelector(`.teamy-search[data-filter-target="${targetSelector}"]`);
    const activePill = document.querySelector(`.filter-pills[data-filter-group="${targetSelector}"] .filter-pill.active`);
    const query = (search?.value || "").trim().toLowerCase();
    const pillValue = activePill?.dataset.filterValue || "";
    let visible = 0;

    items.forEach((item) => {
      const haystack = (item.dataset.filterText || "").toLowerCase();
      const matchesSearch = !query || haystack.includes(query);
      const matchesPill = !pillValue || item.dataset.filterValue === pillValue;
      const show = matchesSearch && matchesPill;
      item.classList.toggle("d-none", !show);
      if (show) {
        visible += 1;
      }
    });

    const empty = document.querySelector(".filter-empty");
    if (empty) {
      empty.classList.toggle("d-none", visible > 0);
    }
  }

  document.querySelectorAll(".teamy-search[data-filter-target]").forEach((input) => {
    input.addEventListener("input", () => applyFilters(input.dataset.filterTarget));
  });

  document.querySelectorAll(".filter-pills[data-filter-group]").forEach((group) => {
    group.addEventListener("click", (event) => {
      const button = event.target.closest(".filter-pill");
      if (!button) {
        return;
      }

      group.querySelectorAll(".filter-pill").forEach((pill) => pill.classList.remove("active"));
      button.classList.add("active");
      applyFilters(group.dataset.filterGroup);
    });
  });

  const fieldSelect = document.querySelector("[data-field-select]");
  document.querySelectorAll("[data-field-choice]").forEach((choice) => {
    choice.addEventListener("click", () => {
      if (!fieldSelect) {
        return;
      }

      fieldSelect.value = choice.dataset.fieldChoice || "";
      document.querySelectorAll("[data-field-choice]").forEach((item) => item.classList.remove("is-selected"));
      choice.classList.add("is-selected");
      fieldSelect.dispatchEvent(new Event("change", { bubbles: true }));
    });
  });

  if (fieldSelect?.value) {
    document.querySelector(`[data-field-choice="${fieldSelect.value}"]`)?.classList.add("is-selected");
  }

  document.querySelectorAll("[data-slot-hour]").forEach((slot) => {
    slot.addEventListener("click", () => {
      const input = document.querySelector("input[type='datetime-local']");
      if (!input) {
        return;
      }

      const date = input.value ? new Date(input.value) : new Date();
      if (date < new Date()) {
        date.setDate(date.getDate() + 1);
      }
      date.setHours(Number.parseInt(slot.dataset.slotHour || "18", 10), 0, 0, 0);
      input.value = `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}T${String(date.getHours()).padStart(2, "0")}:00`;
      document.querySelectorAll("[data-slot-hour]").forEach((item) => item.classList.remove("active"));
      slot.classList.add("active");
    });
  });

  document.querySelectorAll("[data-password-toggle]").forEach((button) => {
    button.addEventListener("click", () => {
      const input = button.closest(".floating-field")?.querySelector("input");
      if (!input) {
        return;
      }

      const show = input.type === "password";
      input.type = show ? "text" : "password";
      button.textContent = show ? "Hide" : "Show";
      button.setAttribute("aria-label", show ? "Hide password" : "Show password");
    });
  });

  document.querySelectorAll("[data-toggle-members]").forEach((button) => {
    button.addEventListener("click", () => {
      const panel = document.querySelector("[data-members-expanded]");
      if (!panel) {
        return;
      }

      panel.classList.toggle("d-none");
      button.textContent = panel.classList.contains("d-none") ? "Show all team members" : "Hide team members";
    });
  });

  document.querySelectorAll("[data-upload-zone] input[type='file']").forEach((input) => {
    input.addEventListener("change", () => {
      const zone = input.closest("[data-upload-zone]");
      const label = zone?.querySelector("span");
      if (label && input.files?.length) {
        label.textContent = input.files.length === 1 ? input.files[0].name : `${input.files.length} files selected`;
      }
      zone?.classList.toggle("has-file", Boolean(input.files?.length));
    });
  });

  const paymentForm = document.querySelector("[data-payment-form]");
  if (paymentForm) {
    const numberInput = paymentForm.querySelector("[data-card-number]");
    const expiryInput = paymentForm.querySelector("[data-card-expiry]");
    const cvvInput = paymentForm.querySelector("[data-card-cvv]");
    const previewNumber = document.querySelector("[data-card-preview-number]");
    const previewName = document.querySelector("[data-card-preview-name]");
    const previewExpiry = document.querySelector("[data-card-preview-expiry]");

    numberInput?.addEventListener("input", () => {
      const digits = numberInput.value.replace(/\D/g, "").slice(0, 16);
      numberInput.value = digits.replace(/(\d{4})(?=\d)/g, "$1 ");
      if (previewNumber) {
        previewNumber.textContent = numberInput.value || "•••• •••• •••• ••••";
      }
    });

    expiryInput?.addEventListener("input", () => {
      const digits = expiryInput.value.replace(/\D/g, "").slice(0, 4);
      expiryInput.value = digits.length > 2 ? `${digits.slice(0, 2)}/${digits.slice(2)}` : digits;
      if (previewExpiry) {
        previewExpiry.textContent = expiryInput.value || "MM/YY";
      }
    });

    cvvInput?.addEventListener("input", () => {
      cvvInput.value = cvvInput.value.replace(/\D/g, "").slice(0, 4);
    });

    paymentForm.querySelector("[name='CardholderName']")?.addEventListener("input", (event) => {
      if (previewName) {
        previewName.textContent = event.target.value || "CARDHOLDER";
      }
    });

    paymentForm.addEventListener("submit", () => {
      paymentForm.querySelector(".auth-submit")?.classList.add("is-loading");
      document.querySelector("[data-card-preview]")?.classList.add("is-processing");
    });
  }

  const loginForm = document.querySelector("[data-ajax-login='true']");
  if (loginForm) {
    loginForm.addEventListener("submit", async (event) => {
      event.preventDefault();

      const scene = document.querySelector(".goal-scene");
      const feedback = loginForm.querySelector("[data-auth-feedback]");
      const submit = loginForm.querySelector(".auth-submit");
      const url = loginForm.dataset.loginUrl;
      const formData = new FormData(loginForm);

      scene?.classList.remove("goal-success", "goal-failure");
      feedback?.classList.remove("is-success", "is-error");
      submit?.classList.add("is-loading");

      try {
        const response = await fetch(url, {
          method: "POST",
          body: formData,
          headers: { "X-Requested-With": "XMLHttpRequest" }
        });
        const result = await response.json();

        if (result.succeeded) {
          scene?.classList.add("goal-success");
          if (feedback) {
            feedback.textContent = "Top corner. Welcome back.";
            feedback.classList.add("is-success");
          }
          setTimeout(() => {
            window.location.href = result.redirectUrl || "/";
          }, prefersReducedMotion ? 150 : 1500);
        } else {
          scene?.classList.add("goal-failure");
          if (feedback) {
            feedback.textContent = result.error || "The goalkeeper saved it. Check your credentials.";
            feedback.classList.add("is-error");
          }
          submit?.classList.remove("is-loading");
        }
      } catch {
        scene?.classList.add("goal-failure");
        if (feedback) {
          feedback.textContent = "Could not reach the server. Try again.";
          feedback.classList.add("is-error");
        }
        submit?.classList.remove("is-loading");
      }
    });
  }
})();
